using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library.BorrowTickets.Dto;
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

        // GET 1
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
                ReaderName = reader.FullName,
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

        // GET LIST
        public async Task<List<BorrowTicketDto>> GetListAsync(BorrowTicketInput input)
        {
            var tickets = await _borrowTicketRepository.GetAllListAsync();
            var readers = await _readerRepository.GetAllListAsync();
            var details = await _borrowTicketDetailRepository.GetAllListAsync();
            var books = await _bookRepository.GetAllListAsync();

            if (!string.IsNullOrEmpty(input.Search))
            {
                var searchNormalized = RemoveDiacritics(input.Search.ToLower());
                var matchedReaderIds = readers
                    .Where(r => RemoveDiacritics(r.FullName.ToLower()).Contains(searchNormalized)
                             || r.CardNumber.Contains(input.Search))
                    .Select(r => r.Id)
                    .ToList();
                tickets = tickets
                    .Where(t => matchedReaderIds.Contains(t.ReaderId))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(input.Status))
                tickets = tickets.Where(t => t.Status == input.Status).ToList();

            if (input.ReaderId.HasValue)
                tickets = tickets.Where(t => t.ReaderId == input.ReaderId.Value).ToList();

            if (input.FromDate.HasValue)
                tickets = tickets
                    .Where(t => t.BorrowDate.Date >= input.FromDate.Value.Date)
                    .ToList();

            if (input.ToDate.HasValue)
                tickets = tickets
                    .Where(t => t.BorrowDate.Date <= input.ToDate.Value.Date)
                    .ToList();

            return tickets.Select(t =>
            {
                var reader = readers.FirstOrDefault(r => r.Id == t.ReaderId);
                var ticketDetails = details.Where(d => d.BorrowTicketId == t.Id).ToList();

                return new BorrowTicketDto
                {
                    Id = t.Id,
                    ReaderId = t.ReaderId,
                    ReaderName = reader?.FullName,
                    CardNumber = reader?.CardNumber,
                    BorrowDate = t.BorrowDate,
                    DueDate = t.DueDate,
                    Status = t.Status,
                    Note = t.Note,
                    Details = ticketDetails.Select(d => new BorrowTicketDetailDto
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
            }).ToList();
        }

        // CREATE
        [AbpAuthorize]
        public async Task CreateAsync(BorrowTicketCreateInput input)
        {
            if (input.Details == null || !input.Details.Any())
                throw new UserFriendlyException("Phiếu mượn phải có ít nhất 1 cuốn sách!");

            var reader = await _readerRepository.GetAsync(input.ReaderId);
            if (!reader.IsActive)
                throw new UserFriendlyException("Thẻ đã bị khóa!");
            if (reader.CardExpiryDate.Date < DateTime.Now.Date)
                throw new UserFriendlyException("Thẻ độc giả đã hết hạn!");

            var duplicateBook = input.Details
                .GroupBy(d => d.BookId)
                .FirstOrDefault(g => g.Count() > 1);
            if (duplicateBook != null)
                throw new UserFriendlyException("Không thể mượn 2 cuốn sách giống nhau!");

            var totalQuantity = input.Details.Sum(d => d.Quantity);
            if (totalQuantity > 5)
                throw new UserFriendlyException("Tổng số sách mượn không được quá 5 cuốn!");

            var currentTickets = await _borrowTicketRepository
                .GetAllListAsync(t => t.ReaderId == input.ReaderId
                                   && (t.Status == BorrowStatus.Borrowing
                                    || t.Status == BorrowStatus.Overdue));

            var allDetails = await _borrowTicketDetailRepository.GetAllListAsync();
            var activeBorrowDetails = allDetails
                .Where(d => currentTickets.Any(t => t.Id == d.BorrowTicketId)
                         && d.Status != BorrowStatus.Returned
                         && d.Status != BorrowStatus.ReturnedLate
                         && d.Status != BorrowStatus.Damaged
                         && d.Status != BorrowStatus.Lost)
                .ToList();

            var currentBorrowingCount = activeBorrowDetails.Sum(d => d.Quantity);
            if (currentBorrowingCount + totalQuantity > 5)
                throw new UserFriendlyException(
                    $"Độc giả đang mượn {currentBorrowingCount} cuốn, " +
                    $"chỉ được mượn thêm tối đa {5 - currentBorrowingCount} cuốn!");

            var currentBorrowingBookIds = activeBorrowDetails.Select(d => d.BookId).ToList();
            var bookIds = input.Details.Select(d => d.BookId).ToList();
            var books = await _bookRepository.GetAllListAsync(b => bookIds.Contains(b.Id));
            var bookDict = books.ToDictionary(b => b.Id);

            foreach (var detail in input.Details)
            {
                if (!bookDict.TryGetValue(detail.BookId, out var book))
                    throw new UserFriendlyException("Không tìm thấy sách!");
                if (currentBorrowingBookIds.Contains(detail.BookId))
                    throw new UserFriendlyException($"Độc giả đang mượn cuốn '{book.Title}' rồi!");
                if (book.TotalBooks < detail.Quantity)
                    throw new UserFriendlyException($"Sách '{book.Title}' không đủ số lượng!");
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
                await _bookRepository.UpdateAsync(book);
            }
            await _notificationRepository.InsertAsync(new Notification
            {
                ReaderId = input.ReaderId,
                Type = "Success",
                Title = "Mượn sách thành công",
                Content = $"Admin vừa xác nhận cho bạn mượn sách. Mã phiếu: #{ticketId}. Hạn trả là {input.DueDate:dd/MM/yyyy}.",
                IsRead = false,
                CreatedDate = DateTime.Now
            });
        }

        // RETURN ALL
        [AbpAuthorize]
        public async Task ReturnAsync(BorrowTicketReturnInput input)
        {
            var ticket = await _borrowTicketRepository.GetAsync(input.Id);

            if (ticket.Status == BorrowStatus.Returned || ticket.Status == BorrowStatus.ReturnedLate)
                throw new UserFriendlyException("Phiếu này đã được trả!");

            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == ticket.Id);

            foreach (var detail in details.Where(d =>
                d.Status != BorrowStatus.Returned &&
                d.Status != BorrowStatus.ReturnedLate &&
                d.Status != BorrowStatus.Damaged &&
                d.Status != BorrowStatus.Lost))
            {
                detail.ReturnDate = DateTime.Now;
                detail.Status = DateTime.Now.Date > ticket.DueDate.Date
                    ? BorrowStatus.ReturnedLate
                    : BorrowStatus.Returned;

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
            string notiTitle = ticket.Status == BorrowStatus.ReturnedLate ? "Trả sách trễ hạn" : "Trả sách thành công";
            string notiType = ticket.Status == BorrowStatus.ReturnedLate ? "Warning" : "Success";
            string notiContent = ticket.Status == BorrowStatus.ReturnedLate
                ? $"Phiếu mượn #{ticket.Id} đã được trả nhưng bị TRỄ HẠN. Vui lòng chú ý thời gian mượn lần sau."
                : $"Cảm ơn bạn! Phiếu mượn #{ticket.Id} đã hoàn tất trả sách thành công.";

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

        // UPDATE OVERDUE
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

        // DELETE
        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            var ticket = await _borrowTicketRepository.GetAsync(id);

            if (ticket.Status == BorrowStatus.Borrowing || ticket.Status == BorrowStatus.Overdue)
                throw new UserFriendlyException("Không thể xóa phiếu đang mượn!");

            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == id);

            foreach (var detail in details)
            {
                // ← Xóa Fine liên quan
                var fines = await _fineRepository
                    .GetAllListAsync(f => f.BorrowTicketDetailId == detail.Id);
                foreach (var fine in fines)
                    await _fineRepository.DeleteAsync(fine);

                await _borrowTicketDetailRepository.DeleteAsync(detail);
            }

            await _borrowTicketRepository.DeleteAsync(id);
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}