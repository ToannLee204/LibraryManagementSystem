using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.UI;
using InternProject.Library.BorrowTickets.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BorrowTickets
{
    public class BorrowTicketDetailAppService : ApplicationService, IBorrowTicketDetailAppService
    {
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Book, int> _bookRepository;

        public BorrowTicketDetailAppService(
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Book, int> bookRepository)
        {
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _bookRepository = bookRepository;
        }

        // GET DETAIL LIST
        public async Task<List<BorrowTicketDetailDto>> GetDetailListAsync(int borrowTicketId)
        {
            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == borrowTicketId);

            if (!details.Any()) return [];

            // Chỉ load sách liên quan
            var bookIds = details.Select(d => d.BookId).ToList();
            var books = await _bookRepository
                .GetAllListAsync(b => bookIds.Contains(b.Id));
            var bookDict = books.ToDictionary(b => b.Id);

            return details.Select(d =>
            {
                bookDict.TryGetValue(d.BookId, out var book);
                return new BorrowTicketDetailDto
                {
                    Id = d.Id,
                    BorrowTicketId = d.BorrowTicketId,
                    BookId = d.BookId,
                    BookTitle = book?.Title,
                    BookCover = book?.CoverImage,
                    Quantity = d.Quantity,
                    ReturnDate = d.ReturnDate,
                    Status = d.Status
                };
            }).ToList();
        }

        [AbpAuthorize]
        public async Task ReturnDetailAsync(BorrowTicketDetailReturnInput input)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(input.DetailId);

            if (detail.Status == "Returned" || detail.Status == "ReturnedLate")
                throw new UserFriendlyException("Sách này đã được trả!");

            var ticket = await _borrowTicketRepository.GetAsync(detail.BorrowTicketId);

            detail.ReturnDate = input.ReturnDate ?? DateTime.Now;

            // ← Kiểm tra trả muộn
            detail.Status = detail.ReturnDate.Value.Date > ticket.DueDate.Date
                ? "ReturnedLate"
                : "Returned";

            await _borrowTicketDetailRepository.UpdateAsync(detail);

            var book = await _bookRepository.GetAsync(detail.BookId);
            book.TotalBooks += detail.Quantity;
            await _bookRepository.UpdateAsync(book);

            await UpdateTicketStatusAsync(detail.BorrowTicketId);
        }

        [AbpAuthorize]
        public async Task AddDetailAsync(int borrowTicketId, BorrowTicketDetailCreateInput input)
        {
            if (input.Quantity <= 0)
                throw new UserFriendlyException("Số lượng phải lớn hơn 0!");

            var ticket = await _borrowTicketRepository.GetAsync(borrowTicketId);
            if (ticket.Status == BorrowStatus.Returned)
                throw new UserFriendlyException("Phiếu này đã hoàn thành!");
            if (ticket.Status == BorrowStatus.Overdue)
                throw new UserFriendlyException("Phiếu này đã quá hạn, không thể thêm sách!");

            var book = await _bookRepository.GetAsync(input.BookId);
            if (book.TotalBooks < input.Quantity)
                throw new UserFriendlyException($"Sách '{book.Title}' không đủ số lượng!");

            // Kiểm tra sách đã tồn tại trong phiếu chưa
            var existingDetail = await _borrowTicketDetailRepository
                .FirstOrDefaultAsync(d => d.BorrowTicketId == borrowTicketId
                                       && d.BookId == input.BookId
                                       && d.Status == BorrowStatus.Borrowing);

            if (existingDetail != null)
            {
                var newQuantity = existingDetail.Quantity + input.Quantity;
                if (book.TotalBooks < input.Quantity)
                    throw new UserFriendlyException($"Sách '{book.Title}' không đủ số lượng!");

                existingDetail.Quantity = newQuantity;
                await _borrowTicketDetailRepository.UpdateAsync(existingDetail);
            }
            else
            {
                await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail
                {
                    BorrowTicketId = borrowTicketId,
                    BookId = input.BookId,
                    Quantity = input.Quantity,
                    Status = BorrowStatus.Borrowing
                });
            }

            // Giảm số lượng sách
            book.TotalBooks -= input.Quantity;
            await _bookRepository.UpdateAsync(book);
        }

        [AbpAuthorize]
        public async Task RemoveDetailAsync(int detailId)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Returned)
                throw new UserFriendlyException("Không thể xóa sách đã trả!");
            if (detail.Status == BorrowStatus.Overdue)
                throw new UserFriendlyException("Không thể xóa sách đang quá hạn, vui lòng trả sách trước!");

            // Kiểm tra có phải detail cuối không
            var allDetails = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == detail.BorrowTicketId);
            if (allDetails.Count == 1)
                throw new UserFriendlyException("Phiếu mượn phải có ít nhất 1 cuốn sách!");

            var book = await _bookRepository.GetAsync(detail.BookId);
            book.TotalBooks += detail.Quantity;
            await _bookRepository.UpdateAsync(book);

            await _borrowTicketDetailRepository.DeleteAsync(detailId);

            // Cập nhật trạng thái phiếu
            await UpdateTicketStatusAsync(detail.BorrowTicketId);
        }

        // Cập nhật trạng thái phiếu sau khi trả/xóa detail
        private async Task UpdateTicketStatusAsync(int borrowTicketId)
        {
            var ticket = await _borrowTicketRepository.GetAsync(borrowTicketId);
            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == borrowTicketId);

            if (details.All(d => d.Status == "Returned" || d.Status == "ReturnedLate"))
            {
                // Nếu có ít nhất 1 cuốn trả muộn → phiếu trả muộn
                ticket.Status = details.Any(d => d.Status == "ReturnedLate")
                    ? "ReturnedLate"
                    : "Returned";
            }
            else if (details.Any(d => d.Status == "Overdue"))
                ticket.Status = "Overdue";
            else
                ticket.Status = "Borrowing";

            await _borrowTicketRepository.UpdateAsync(ticket);
        }
    }
}
