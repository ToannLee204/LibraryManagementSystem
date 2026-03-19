using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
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

        public BorrowTicketAppService(
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Book, int> bookRepository,
            IRepository<Reader, int> readerRepository)
        {
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _bookRepository = bookRepository;
            _readerRepository = readerRepository;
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

        public async Task<List<BorrowTicketDto>> GetListAsync(BorrowTicketInput input)
        {

            var tickets = await _borrowTicketRepository.GetAllListAsync();
            var readers = await _readerRepository.GetAllListAsync();
            var details = await _borrowTicketDetailRepository.GetAllListAsync();
            var books = await _bookRepository.GetAllListAsync();

            //chuyeenr list -> dict vs key = id
            var readerDict = readers.ToDictionary(r => r.Id);
            var bookDict = books.ToDictionary(b => b.Id);
            var detailsByTicket = details
                .GroupBy(d => d.BorrowTicketId)
                .ToDictionary(g => g.Key, g => g.ToList());

            IEnumerable<BorrowTicket> query = tickets;

            if (!string.IsNullOrEmpty(input.Search))
            {
                var searchNormalized = RemoveDiacritics(input.Search.ToLower());
                var matchedReaderIds = readerDict.Values
                    .Where(r => RemoveDiacritics(r.FullName.ToLower()).Contains(searchNormalized)
                             || r.CardNumber.Contains(input.Search))
                    .Select(r => r.Id)
                    .ToHashSet(); 

                query = query.Where(t => matchedReaderIds.Contains(t.ReaderId));
            }

            if (!string.IsNullOrEmpty(input.Status))
                query = query.Where(t => t.Status == input.Status);

            if (input.ReaderId.HasValue)
                query = query.Where(t => t.ReaderId == input.ReaderId.Value);

            if (input.FromDate.HasValue)
                query = query.Where(t => t.BorrowDate.Date >= input.FromDate.Value.Date);

            if (input.ToDate.HasValue)
                query = query.Where(t => t.BorrowDate.Date <= input.ToDate.Value.Date);

            return query.Select(t =>
            {
                readerDict.TryGetValue(t.ReaderId, out var reader);
                detailsByTicket.TryGetValue(t.Id, out var ticketDetails);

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
                    Details = (ticketDetails ?? []).Select(d =>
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
                    }).ToList()
                };
            }).ToList();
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

        // create
        [AbpAuthorize]
        public async Task CreateAsync(BorrowTicketCreateInput input)
        {
            //ktra ddaauf vaof
            if(input.Details == null || !input.Details.Any()) 
                throw new UserFriendlyException("Phiếu mượn phải ít nhất 1 cuốn sách!");

            //ktra thẻ độc giả 
            var reader = await _readerRepository.GetAsync(input.ReaderId);
            if (!reader.IsActive)
                throw new UserFriendlyException("Thẻ đã bị khóa!");
            if (reader.CardExpiryDate.Date < DateTime.Now.Date)
                throw new UserFriendlyException("Thẻ độc giả đã hết hạn!");

            var bookIds = input.Details.Select(d => d.BookId).ToList();
            var books = await _bookRepository.GetAllListAsync(b => bookIds.Contains(b.Id));
            var bookDict = books.ToDictionary(b => b.Id);

            foreach (var detail in input.Details)
            {
                if (!bookDict.TryGetValue(detail.BookId, out var book))
                    throw new UserFriendlyException("Không tìm thấy sách!");
                if (book.TotalBooks < detail.Quantity)
                    throw new UserFriendlyException($"Sách '{book.Title}' không đủ số lượng!");
            }

            // Tạo phiếu mượn
            var ticket = new BorrowTicket
            {
                ReaderId = input.ReaderId,
                BorrowDate = DateTime.Now,
                DueDate = input.DueDate,
                Status = BorrowStatus.Borrowing, // dùng const/enum
                Note = input.Note
            };
            var ticketId = await _borrowTicketRepository.InsertAndGetIdAsync(ticket);

            // Thêm chi tiết + giảm số lượng 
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
        }

        [AbpAuthorize]
        public async Task ReturnAsync(BorrowTicketReturnInput input)
        {
            var ticket = await _borrowTicketRepository.GetAsync(input.Id);

            if (ticket.Status == "Returned" || ticket.Status == "ReturnedLate")
                throw new UserFriendlyException("Phiếu này đã được trả!");

            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == ticket.Id);

            foreach (var detail in details.Where(d => d.Status != "Returned" && d.Status != "ReturnedLate"))
            {
                detail.ReturnDate = DateTime.Now;

                // ← Kiểm tra trả muộn
                detail.Status = DateTime.Now.Date > ticket.DueDate.Date
                    ? "ReturnedLate"
                    : "Returned";

                await _borrowTicketDetailRepository.UpdateAsync(detail);

                var book = await _bookRepository.GetAsync(detail.BookId);
                book.TotalBooks += detail.Quantity;
                await _bookRepository.UpdateAsync(book);
            }

            // Cập nhật trạng thái phiếu
            ticket.Status = DateTime.Now.Date > ticket.DueDate.Date
                ? "ReturnedLate"
                : "Returned";

            if (!string.IsNullOrEmpty(input.Note))
                ticket.Note = input.Note;

            await _borrowTicketRepository.UpdateAsync(ticket);
        }

        public async Task UpdateOverdueAsync()
        {
            var today = DateTime.Now.Date;

            // Lấy all ticket quá hạn
            var overdueTickets = await _borrowTicketRepository
                .GetAllListAsync(t => t.Status == BorrowStatus.Borrowing
                                   && t.DueDate.Date < today);

            if (!overdueTickets.Any()) return;

            var overdueTicketIds = overdueTickets.Select(t => t.Id).ToList();

            // Load all details liên quan
            var overdueDetails = await _borrowTicketDetailRepository
                .GetAllListAsync(d => overdueTicketIds.Contains(d.BorrowTicketId)
                                   && d.Status == BorrowStatus.Borrowing);

            // Update all details
            foreach (var detail in overdueDetails)
            {
                detail.Status = BorrowStatus.Overdue;
                await _borrowTicketDetailRepository.UpdateAsync(detail);
            }

            // Update tất cả tickets
            foreach (var ticket in overdueTickets)
            {
                ticket.Status = BorrowStatus.Overdue;
                await _borrowTicketRepository.UpdateAsync(ticket);
            }
        }

        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            var ticket = await _borrowTicketRepository.GetAsync(id);

            if (ticket.Status == BorrowStatus.Borrowing)
                throw new UserFriendlyException("Không thể xóa phiếu đang mượn!");

            if (ticket.Status == BorrowStatus.Overdue)
                throw new UserFriendlyException("Không thể xóa phiếu đang quá hạn!");

            // Xóa details trước, ticket sau
            var details = await _borrowTicketDetailRepository
                .GetAllListAsync(d => d.BorrowTicketId == id);

            foreach (var detail in details)
                await _borrowTicketDetailRepository.DeleteAsync(detail);

            await _borrowTicketRepository.DeleteAsync(id);
        }

    }
}