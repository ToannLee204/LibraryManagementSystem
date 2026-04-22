using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library.BorrowTickets.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BorrowTickets
{
    public class BorrowTicketAppService : ApplicationService, IBorrowTicketAppService
    {
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<LibraryFine, int> _fineRepository;
        private readonly IRepository<Notification, int> _notificationRepository;


        public BorrowTicketAppService(
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Book, int> bookRepository,
            IRepository<Reader, int> readerRepository,
            IRepository<LibraryFine, int> fineRepository,
            IRepository<Notification, int> notificationRepository)
        {
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _bookRepository = bookRepository;
            _readerRepository = readerRepository;
            _fineRepository = fineRepository;
            _notificationRepository = notificationRepository;
        }


        [AbpAuthorize("Pages.Borrow.View")]
        public async Task<BorrowTicketDto> GetAsync(EntityDto<int> input)
        {
            var ticket = await _borrowTicketRepository.GetAsync(input.Id);
            var reader = await _readerRepository.GetAsync(ticket.ReaderId);
            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == ticket.Id);
            var books = await _bookRepository.GetAllListAsync();

            return new BorrowTicketDto
            {
                Id = ticket.Id,
                ReaderId = ticket.ReaderId,
                FullName = reader.FullName,
                CardNumber = reader.CardNumber,
                BorrowDate = ticket.BorrowDate,
                DueDate = ticket.DueDate,
                Status = ticket.Status,
                Note = ticket.Note,
                Details = details.Select(d => new BorrowTicketDetailDto
                {
                    Id = d.Id,
                    BorrowTicketId = d.BorrowTicketId,
                    BookId = d.BookId,
                    BookTitle = books.FirstOrDefault(b => b.Id == d.BookId)?.Title,
                    BookCover = books.FirstOrDefault(b => b.Id == d.BookId)?.CoverImage,
                    Quantity = d.Quantity,
                    ReturnDate = d.ReturnDate,
                    Status = d.Status
                }).ToList()
            };
        }

        [AbpAuthorize("Pages.Borrow.View")]
        public async Task<ListResultDto<BorrowTicketDto>> GetListAsync(BorrowTicketInput input)
        {
            var query = _borrowTicketRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                var keyword = input.Search.ToLower();

                query = query.Where(x =>
                    x.Reader.FullName.ToLower().Contains(keyword) ||
                    (x.Reader.CardNumber != null && x.Reader.CardNumber.ToLower().Contains(keyword))
                );
            }

            if (!string.IsNullOrEmpty(input.Status))
                query = query.Where(x => x.Status == input.Status);

            if (input.ReaderId.HasValue)
                query = query.Where(x => x.ReaderId == input.ReaderId);

            if (input.FromDate.HasValue)
                query = query.Where(x => x.BorrowDate >= input.FromDate.Value);

            if (input.ToDate.HasValue)
                query = query.Where(x => x.BorrowDate <= input.ToDate.Value);

            var tickets = await query.ToListAsync();

            var ticketIds = tickets.Select(x => x.Id).ToList();
            var readerIds = tickets.Select(x => x.ReaderId).Distinct().ToList();

            var readers = await _readerRepository.GetAllListAsync(r => readerIds.Contains(r.Id));
            var readerDict = readers.ToDictionary(x => x.Id);

            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => ticketIds.Contains(d.BorrowTicketId));

            var bookIds = details.Select(x => x.BookId).Distinct().ToList();
            var books = await _bookRepository.GetAllListAsync(b => bookIds.Contains(b.Id));
            var bookDict = books.ToDictionary(x => x.Id);

            var dtoList = tickets.Select(t =>
            {
                readerDict.TryGetValue(t.ReaderId, out var reader);

                var ticketDetails = details
                    .Where(d => d.BorrowTicketId == t.Id)
                    .Select(d =>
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

                return new BorrowTicketDto
                {
                    Id = t.Id,
                    ReaderId = t.ReaderId,
                    FullName = reader?.FullName,
                    CardNumber = reader?.CardNumber,
                    BorrowDate = t.BorrowDate,
                    DueDate = t.DueDate,
                    Status = t.Status,
                    Note = t.Note,
                    Details = ticketDetails
                };
            }).ToList();

            return new ListResultDto<BorrowTicketDto>(dtoList);
        }

        [AbpAuthorize("Pages.Borrow.Create")]
        public async Task CreateAsync(BorrowTicketCreateInput input)
        {
            if (input.Details == null || !input.Details.Any())
                throw new UserFriendlyException("Phiếu mượn phải có ít nhất 1 cuốn sách!");

            var reader = await _readerRepository.GetAsync(input.ReaderId);

            if (!reader.IsActive)
                throw new UserFriendlyException("Thẻ đã bị khóa!");

            if (reader.CardExpiryDate.Date < DateTime.Now.Date)
                throw new UserFriendlyException("Thẻ độc giả đã hết hạn!");

            if ((input.DueDate.Date - DateTime.Now.Date).TotalDays > 30)
            {
                throw new UserFriendlyException("Chỉ được mượn sách tối đa 30 ngày!");
            }

            if (input.Details.Select(x => x.BookId).Distinct().Count() != input.Details.Count)
                throw new UserFriendlyException("Không thể mượn 2 cuốn sách giống nhau!");

            var totalQuantity = input.Details.Sum(d => d.Quantity);

            if (totalQuantity > 5)
                throw new UserFriendlyException("Tổng số sách mượn không được quá 5 cuốn!");

            var currentTickets = await _borrowTicketRepository.GetAllListAsync(t =>
                t.ReaderId == input.ReaderId &&
                (t.Status == BorrowStatus.Borrowing ||
                 t.Status == BorrowStatus.Overdue));

            var ticketIds = currentTickets.Select(t => t.Id).ToList();

            var activeBorrowDetails =
                await _borrowTicketDetailRepository.GetAllListAsync(d =>
                    ticketIds.Contains(d.BorrowTicketId) &&
                    d.Status != BorrowStatus.Returned &&
                    d.Status != BorrowStatus.ReturnedLate &&
                    d.Status != BorrowStatus.Damaged &&
                    d.Status != BorrowStatus.Lost);

            var currentBorrowingCount = activeBorrowDetails.Sum(d => d.Quantity);

            if (currentBorrowingCount + totalQuantity > 5)
                throw new UserFriendlyException(
                    $"Độc giả đang mượn {currentBorrowingCount} cuốn, " +
                    $"chỉ được mượn thêm tối đa {5 - currentBorrowingCount} cuốn!");

            var currentBorrowingBookIds =
                activeBorrowDetails.Select(d => d.BookId).ToList();

            var bookIds = input.Details.Select(d => d.BookId).ToList();

            var books = await _bookRepository.GetAllListAsync(b => bookIds.Contains(b.Id));
            var bookDict = books.ToDictionary(b => b.Id);

            foreach (var detail in input.Details)
            {
                if (!bookDict.TryGetValue(detail.BookId, out var book))
                    throw new UserFriendlyException("Không tìm thấy sách!");

                if (currentBorrowingBookIds.Contains(detail.BookId))
                    throw new UserFriendlyException(
                        $"Độc giả đang mượn cuốn '{book.Title}' rồi!");

                if (book.TotalBooks < detail.Quantity)
                    throw new UserFriendlyException(
                        $"Sách '{book.Title}' không đủ số lượng!");
            }

            var ticket = new BorrowTicket
            {
                ReaderId = input.ReaderId,
                BorrowDate = DateTime.Now,
                DueDate = input.DueDate,
                Status = BorrowStatus.Borrowing,
                Note = input.Note
            };

            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(ticket);

            foreach (var detail in input.Details)
            {
                await _borrowTicketDetailRepository.InsertAsync(new BorrowTicketDetail
                {
                    BorrowTicketId = ticketId,
                    BookId = detail.BookId,
                    Quantity = detail.Quantity,
                    Status = BorrowStatus.Borrowing
                });

                var book = bookDict[detail.BookId];
                book.TotalBooks -= detail.Quantity;
            }

            await _notificationRepository.InsertAsync(new Notification
            {
                ReaderId = input.ReaderId,
                Type = "Success",
                Title = "Mượn sách thành công",
                Content =
                    $"Admin vừa xác nhận cho bạn mượn sách. " +
                    $"Mã phiếu: #{ticketId}. Hạn trả là {input.DueDate:dd/MM/yyyy}.",
                IsRead = false,
                CreatedDate = DateTime.Now
            });
        }

        [AbpAuthorize("Pages.Borrow.Return")]
        public async Task ReturnAsync(BorrowTicketReturnInput input)
        {
            var ticket = await _borrowTicketRepository.GetAsync(input.Id);

            if (ticket.Status == BorrowStatus.Returned || ticket.Status == BorrowStatus.ReturnedLate)
                throw new UserFriendlyException("Phiếu này đã được trả!");

            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == ticket.Id);

            decimal totalLateFee = 0;

            foreach (var detail in details.Where(d =>
                d.Status != BorrowStatus.Returned &&
                d.Status != BorrowStatus.ReturnedLate &&
                d.Status != BorrowStatus.Damaged &&
                d.Status != BorrowStatus.Lost))
            {
                detail.ReturnDate = DateTime.Now;

                if (detail.ReturnDate.Value.Date > ticket.DueDate.Date)
                {
                    detail.Status = BorrowStatus.ReturnedLate;
                    int daysLate = (detail.ReturnDate.Value.Date - ticket.DueDate.Date).Days;
                    decimal feeForThisBook = daysLate * 5000m * detail.Quantity;
                    totalLateFee += feeForThisBook;

                    await _fineRepository.InsertAsync(new LibraryFine
                    {
                        BorrowTicketDetailId = detail.Id,
                        Amount = feeForThisBook,
                        Reason = "Trả sách trễ hạn",
                        Status = "Unpaid",
                        Note = $"Sách trễ {daysLate} ngày"
                    });
                }
                else
                {
                    detail.Status = BorrowStatus.Returned;
                }

                await _borrowTicketDetailRepository.UpdateAsync(detail);

                var book = await _bookRepository.GetAsync(detail.BookId);
                book.TotalBooks += detail.Quantity;
                await _bookRepository.UpdateAsync(book);
            }

            details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == ticket.Id);

            ticket.Status = BorrowTicketHelper.CalculateTicketStatus(details);
            if (!string.IsNullOrEmpty(input.Note))
                ticket.Note = input.Note;

            await _borrowTicketRepository.UpdateAsync(ticket);

            string notiTitle = "";
            string notiType = "";
            string notiContent = "";

            switch (ticket.Status)
            {
                case BorrowStatus.Returned:
                    notiTitle = "Trả sách thành công";
                    notiType = "Success";
                    notiContent = $"Cảm ơn bạn! Phiếu mượn #{ticket.Id} đã hoàn tất trả sách thành công.";
                    break;
                case BorrowStatus.ReturnedLate:
                    notiTitle = "Trả sách trễ hạn";
                    notiType = "Warning";
                    notiContent = $"Phiếu mượn #{ticket.Id} đã được trả nhưng bị TRỄ HẠN. Tổng phí phạt trễ hạn của bạn là {totalLateFee:N0} VNĐ. Vui lòng thanh toán cho thủ thư.";
                    break;
                case BorrowStatus.Damaged:
                case BorrowStatus.Lost:
                    notiTitle = "Phiếu mượn có vi phạm";
                    notiType = "Danger";
                    notiContent = $"Phiếu mượn #{ticket.Id} đã đóng nhưng có sách bị Hỏng hoặc Mất. Vui lòng kiểm tra lại các khoản phí phạt đền bù tại quầy.";
                    break;
                default:
                    notiTitle = "Cập nhật phiếu mượn";
                    notiType = "Info";
                    notiContent = $"Phiếu mượn #{ticket.Id} đã được cập nhật.";
                    break;
            }

            await _notificationRepository.InsertAsync(new Notification
            {
                ReaderId = ticket.ReaderId,
                Type = notiType,
                Title = notiTitle,
                Content = notiContent,
                IsRead = false,
                CreatedDate = DateTime.Now
            });
        }

        public async Task UpdateOverdueAsync()
        {
            var tickets = await _borrowTicketRepository
                .GetAllListAsync(t => t.Status == BorrowStatus.Borrowing
                                   && t.DueDate.Date < DateTime.Now.Date);

            foreach (var ticket in tickets)
            {
                var details = await _borrowTicketDetailRepository
                    .GetAllListAsync(d => d.BorrowTicketId == ticket.Id
                                       && d.Status == BorrowStatus.Borrowing);
                foreach (var detail in details)
                {
                    detail.Status = BorrowStatus.Overdue;
                    await _borrowTicketDetailRepository.UpdateAsync(detail);
                }

                ticket.Status = BorrowStatus.Overdue;
                await _borrowTicketRepository.UpdateAsync(ticket);
            }
        }

        [AbpAuthorize("Pages.Borrow")]
        public async Task DeleteAsync(int id)
        {
            var ticket = await _borrowTicketRepository.GetAsync(id);

            if (ticket.Status == BorrowStatus.Borrowing || ticket.Status == BorrowStatus.Overdue)
                throw new UserFriendlyException("Không thể xóa phiếu đang mượn!");

            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == id);

            foreach (var detail in details)
            {
                var fines = await _fineRepository
                    .GetAllListAsync(f => f.BorrowTicketDetailId == detail.Id);
                foreach (var fine in fines)
                    await _fineRepository.DeleteAsync(fine);

                await _borrowTicketDetailRepository.DeleteAsync(detail);
            }

            await _borrowTicketRepository.DeleteAsync(id);
        }

        [AbpAuthorize("Pages.Borrow.View")]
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

        [AbpAuthorize("Pages.Borrow.Return")]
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

            if (detail.ReturnDate.Value.Date > ticket.DueDate.Date)
            {
                detail.Status = BorrowStatus.ReturnedLate;
                int daysLate = (detail.ReturnDate.Value.Date - ticket.DueDate.Date).Days;
                decimal lateFee = daysLate * 5000m * detail.Quantity;

                await _fineRepository.InsertAsync(new LibraryFine
                {
                    BorrowTicketDetailId = detail.Id,
                    Amount = lateFee,
                    Reason = "Trả sách trễ hạn",
                    Status = "Unpaid",
                    Note = $"Sách trễ {daysLate} ngày"
                });
            }
            else
            {
                detail.Status = BorrowStatus.Returned;
            }

            await _borrowTicketDetailRepository.UpdateAsync(detail);

            var book = await _bookRepository.GetAsync(detail.BookId);
            book.TotalBooks += detail.Quantity;
            await _bookRepository.UpdateAsync(book);

            await UpdateTicketStatusAsync(detail.BorrowTicketId);
        }

        [AbpAuthorize("Pages.Borrow.Create")]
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

            book.TotalBooks -= input.Quantity;
            await _bookRepository.UpdateAsync(book);
        }

        [AbpAuthorize("Pages.Borrow.Delete")]
        public async Task RemoveDetailAsync(int detailId)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Returned ||
                detail.Status == BorrowStatus.ReturnedLate ||
                detail.Status == BorrowStatus.Damaged ||
                detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Không thể xóa sách đã xử lý!");

            var book = await _bookRepository.GetAsync(detail.BookId);
            book.TotalBooks += detail.Quantity;
            await _bookRepository.UpdateAsync(book);

            await _borrowTicketDetailRepository.DeleteAsync(detailId);
            await UpdateTicketStatusAsync(detail.BorrowTicketId);
        }

        [AbpAuthorize("Pages.Borrow.Approve")]
        public async Task ReportDamagedAsync(int detailId, decimal fineAmount, string note)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Damaged || detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Sách này đã được báo hỏng/mất rồi!");

            detail.ReturnDate = DateTime.Now;
            detail.Status = BorrowStatus.Damaged;
            await _borrowTicketDetailRepository.UpdateAsync(detail);

            await _fineRepository.InsertAsync(new LibraryFine
            {
                BorrowTicketDetailId = detailId,
                Amount = fineAmount,
                Reason = "Sách bị hỏng",
                Status = "Unpaid",
                Note = note
            });

            await UpdateTicketStatusAsync(detail.BorrowTicketId);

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

        [AbpAuthorize("Pages.Borrow.Approve")]
        public async Task ReportLostAsync(int detailId, decimal fineAmount, string note)
        {
            var detail = await _borrowTicketDetailRepository.GetAsync(detailId);

            if (detail.Status == BorrowStatus.Damaged || detail.Status == BorrowStatus.Lost)
                throw new UserFriendlyException("Sách này đã được báo hỏng/mất rồi!");

            detail.ReturnDate = DateTime.Now;
            detail.Status = BorrowStatus.Lost;
            await _borrowTicketDetailRepository.UpdateAsync(detail);

            await _fineRepository.InsertAsync(new LibraryFine
            {
                BorrowTicketDetailId = detailId,
                Amount = fineAmount,
                Reason = "Mất sách",
                Status = "Unpaid",
                Note = note
            });

            await UpdateTicketStatusAsync(detail.BorrowTicketId);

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