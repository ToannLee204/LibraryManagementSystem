using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using Castle.Components.DictionaryAdapter.Xml;
using InternProject.Library.BorrowTickets.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InternProject.Library.BorrowTickets
{
    public class BorrowTicketDetailAppService : ApplicationService, IBorrowTicketDetailAppService
    {
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<LibraryFine, int> _fineRepository;
        private readonly IRepository<Notification, int> _notificationRepository;

        public BorrowTicketDetailAppService(
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Book, int> bookRepository,
            IRepository<LibraryFine, int> fineRepository,
            IRepository<Notification, int> notificationRepository)
        {
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _bookRepository = bookRepository;
            _fineRepository = fineRepository; 
            _notificationRepository = notificationRepository;
        }

        // GET DETAIL LIST
        public async Task<List<BorrowTicketDetailDto>> GetDetailListAsync(int borrowTicketId)
        {
            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == borrowTicketId);
            var books = await _bookRepository.GetAllListAsync();

            return details.Select(d => new BorrowTicketDetailDto
            {
                Id = d.Id,
                BorrowTicketId = d.BorrowTicketId,
                BookId = d.BookId,
                BookTitle = books.FirstOrDefault(b => b.Id == d.BookId) != null
                    ? books.FirstOrDefault(b => b.Id == d.BookId).Title
                    : "[Sách đã bị xóa]",
                BookCover = books.FirstOrDefault(b => b.Id == d.BookId)?.CoverImage,
                Quantity = d.Quantity,
                ReturnDate = d.ReturnDate,
                Status = d.Status
            }).ToList();
        }

        // RETURN DETAIL
        [AbpAuthorize]
        public async Task ReturnDetailAsync(BorrowTicketDetailReturnInput input)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(input.DetailId);
            var ticket = await _borrowTicketRepository.GetAsync(detail.BorrowTicketId);

            if (detail.Status == BorrowStatus.Returned ||
                detail.Status == BorrowStatus.ReturnedLate ||
                detail.Status == BorrowStatus.Damaged ||
                detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Sách này đã được xử lý rồi!");

            detail.ReturnDate = input.ReturnDate ?? DateTime.Now;
            detail.Status = detail.ReturnDate.Value.Date > ticket.DueDate.Date
                ? BorrowStatus.ReturnedLate
                : BorrowStatus.Returned;

            await _borrowTicketDetailRepository.UpdateAsync(detail);

            // Tăng lại số lượng sách vì đã trả
            var book = await _bookRepository.GetAsync(detail.BookId);
            book.TotalBooks += detail.Quantity;
            await _bookRepository.UpdateAsync(book);

            await UpdateTicketStatusAsync(detail.BorrowTicketId);
        }

        // ADD DETAIL
        [AbpAuthorize]
        public async Task AddDetailAsync(int borrowTicketId, BorrowTicketDetailCreateInput input)
        {
            var ticket = await _borrowTicketRepository.GetAsync(borrowTicketId);

            if (ticket.Status == BorrowStatus.Returned || ticket.Status == BorrowStatus.ReturnedLate)
                throw new UserFriendlyException("Phiếu này đã hoàn thành!");

            var book = await _bookRepository.GetAsync(input.BookId);
            if (book.TotalBooks < input.Quantity)
                throw new UserFriendlyException($"Sách '{book.Title}' không đủ số lượng!");

            await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail
            {
                BorrowTicketId = borrowTicketId,
                BookId = input.BookId,
                Quantity = input.Quantity,
                Status = BorrowStatus.Borrowing
            });

            // Giảm số lượng sách
            book.TotalBooks -= input.Quantity;
            await _bookRepository.UpdateAsync(book);
        }

        // REMOVE DETAIL
        [AbpAuthorize]
        public async Task RemoveDetailAsync(int detailId)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Returned ||
                detail.Status == BorrowStatus.ReturnedLate ||
                detail.Status == BorrowStatus.Damaged ||
                detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Không thể xóa sách đã xử lý!");

            // Tăng lại số lượng sách
            var book = await _bookRepository.GetAsync(detail.BookId);
            book.TotalBooks += detail.Quantity;
            await _bookRepository.UpdateAsync(book);

            await _borrowTicketDetailRepository.DeleteAsync(detailId);
            await UpdateTicketStatusAsync(detail.BorrowTicketId);
        }

        // REPORT DAMAGED — Báo hỏng sách
        [AbpAuthorize]
        public async Task ReportDamagedAsync(int detailId, decimal fineAmount, string note)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Damaged || detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Sách này đã được báo hỏng/mất rồi!");

            // Đánh dấu sách bị hỏng
            detail.ReturnDate = DateTime.Now;
            detail.Status = BorrowStatus.Damaged;
            await _borrowTicketDetailRepository.UpdateAsync(detail);

            // Tạo phiếu phạt
            await _fineRepository.InsertAsync(new LibraryFine
            {
                BorrowTicketDetailId = detailId,
                Amount = fineAmount,
                Reason = "Sách bị hỏng",
                Status = "Unpaid",
                Note = note
            });

            // Hỏng -> ko tăng total sách
            await UpdateTicketStatusAsync(detail.BorrowTicketId);

            // Lấy ReaderId của phiếu -> gửi TBao
            var ticket = await _borrowTicketRepository.GetAsync(detail.BorrowTicketId);
            var book = await _bookRepository.GetAsync(detail.BookId);

            string typeText = detail.Status == BorrowStatus.Lost ? "BỊ MẤT" : "BỊ HỎNG";

            await _notificationRepository.InsertAsync(new Notification
            {
                ReaderId = ticket.ReaderId,
                Type = "Danger", 
                Title = "Cảnh báo vi phạm sách",
                Content = $"Cuốn sách '{book.Title}' trong phiếu mượn #{ticket.Id} đã được ghi nhận là {typeText}. Bạn bị phạt khoản tiền: {fineAmount:N0} VNĐ. Lý do: {note}",
                IsRead = false,
                CreatedDate = DateTime.Now
            });
        }

        // Báo mất sách
        [AbpAuthorize]
        public async Task ReportLostAsync(int detailId, decimal fineAmount, string note)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Damaged || detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Sách này đã được báo hỏng/mất rồi!");

            // Đánh dấu sách bị mất
            detail.ReturnDate = DateTime.Now;
            detail.Status = BorrowStatus.Lost;
            await _borrowTicketDetailRepository.UpdateAsync(detail);

            // Tạo phiếu phạt 
            await _fineRepository.InsertAsync(new LibraryFine
            {
                BorrowTicketDetailId = detailId,
                Amount = fineAmount,
                Reason = "Mất sách",
                Status = "Unpaid",
                Note = note
            });

            // Mất -> ko tăng total
            await UpdateTicketStatusAsync(detail.BorrowTicketId);

            // Lấy ReaderId của phiếu -> gửi TBao
            var ticket = await _borrowTicketRepository.GetAsync(detail.BorrowTicketId);
            var book = await _bookRepository.GetAsync(detail.BookId);

            string typeText = detail.Status == BorrowStatus.Lost ? "BỊ MẤT" : "BỊ HỎNG";

            await _notificationRepository.InsertAsync(new Notification
            {
                ReaderId = ticket.ReaderId,
                Type = "Danger",
                Title = "Cảnh báo vi phạm sách",
                Content = $"Cuốn sách '{book.Title}' trong phiếu mượn #{ticket.Id} đã được ghi nhận là {typeText}. Bạn bị phạt khoản tiền: {fineAmount:N0} VNĐ.",
                IsRead = false,
                CreatedDate = DateTime.Now
            });
        }

        // Cập nhật trạng thái phiếu dựa vào tất cả detail
        private async Task UpdateTicketStatusAsync(int borrowTicketId)
        {
            var ticket = await _borrowTicketRepository.GetAsync(borrowTicketId);
            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == borrowTicketId);

            ticket.Status = BorrowTicketHelper.CalculateTicketStatus(details);
            await _borrowTicketRepository.UpdateAsync(ticket);
        }
    }
}
