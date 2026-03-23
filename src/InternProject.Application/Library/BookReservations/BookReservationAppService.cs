using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using InternProject.Library.BookReservations.Dto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BookReservations
{
    public class BookReservationAppService : ApplicationService, IBookReservationAppService
    {
        private readonly IRepository<BookReservation, int> _reservationRepository;
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<Book, int> _bookRepository;

        public BookReservationAppService(
            IRepository<BookReservation, int> reservationRepository,
            IRepository<Reader, int> readerRepository,
            IRepository<Book, int> bookRepository)
        {
            _reservationRepository = reservationRepository;
            _readerRepository = readerRepository;
            _bookRepository = bookRepository;
        }

        public async Task<BookReservationDto> GetAsync(EntityDto<int> input)
        {
            var reservation = await _reservationRepository.GetAsync(input.Id);
            var reader = await _readerRepository.GetAsync(reservation.ReaderId);
            var book = await _bookRepository.GetAsync(reservation.BookId);

            return MapToDto(reservation, reader, book);
        }

        public async Task<List<BookReservationDto>> GetListAsync(BookReservationInput input)
        {
            var reservations = await _reservationRepository.GetAllListAsync();
            var readers = await _readerRepository.GetAllListAsync();
            var books = await _bookRepository.GetAllListAsync();

            if (!string.IsNullOrEmpty(input.Search))
            {
                var searchNormalized = RemoveDiacritics(input.Search.ToLower());
                var matchedReaderIds = readers
                    .Where(r => RemoveDiacritics(r.FullName.ToLower()).Contains(searchNormalized)
                             || r.CardNumber.Contains(input.Search))
                    .Select(r => r.Id).ToList();
                reservations = reservations
                    .Where(r => matchedReaderIds.Contains(r.ReaderId))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(input.Status))
                reservations = reservations.Where(r => r.Status == input.Status).ToList();

            if (input.ReaderId.HasValue)
                reservations = reservations.Where(r => r.ReaderId == input.ReaderId.Value).ToList();

            if (input.FromDate.HasValue)
                reservations = reservations.Where(r => r.ReservationDate.Date >= input.FromDate.Value.Date).ToList();

            if (input.ToDate.HasValue)
                reservations = reservations.Where(r => r.ReservationDate.Date <= input.ToDate.Value.Date).ToList();

            return reservations.Select(r => MapToDto(
                r,
                readers.FirstOrDefault(re => re.Id == r.ReaderId),
                books.FirstOrDefault(b => b.Id == r.BookId)
            )).ToList();
        }

        [AbpAuthorize]
        public async Task CreateAsync(BookReservationCreateInput input)
        {
            var reader = await _readerRepository.GetAsync(input.ReaderId);
            if (!reader.IsActive)
                throw new UserFriendlyException("Thẻ độc giả đã bị khóa!");
            if (reader.CardExpiryDate.Date < DateTime.Now.Date)
                throw new UserFriendlyException("Thẻ độc giả đã hết hạn!");

            var book = await _bookRepository.GetAsync(input.BookId);
            if (book.TotalBooks < input.Quantity)
                throw new UserFriendlyException($"Sách '{book.Title}' không đủ số lượng!");

            if (input.ExpectedDate.Date < DateTime.Now.Date)
                throw new UserFriendlyException("Ngày hẹn không được nhỏ hơn ngày hôm nay!");

            // Kiểm tra đã đặt sách này chưa
            var existing = await _reservationRepository
                .FirstOrDefaultAsync(r => r.ReaderId == input.ReaderId
                                       && r.BookId == input.BookId
                                       && r.Status == "Pending");
            if (existing != null)
                throw new UserFriendlyException("Độc giả đã đặt cuốn sách này rồi!");

            await _reservationRepository.InsertAsync(new BookReservation
            {
                ReaderId = input.ReaderId,
                BookId = input.BookId,
                Quantity = input.Quantity,
                ReservationDate = DateTime.Now,
                ExpectedDate = input.ExpectedDate,
                Status = "Pending",
                Note = input.Note
            });
        }

        [AbpAuthorize]
        public async Task UpdateStatusAsync(BookReservationUpdateStatusInput input)
        {
            var reservation = await _reservationRepository.GetAsync(input.Id);

            if (reservation.Status == "Cancelled" || reservation.Status == "Expired")
                throw new UserFriendlyException("Phiếu đặt này đã bị hủy hoặc hết hạn!");

            reservation.Status = input.Status;
            await _reservationRepository.UpdateAsync(reservation);
        }

        // Tự động hủy quá ngày hẹn
        public async Task UpdateExpiredAsync()
        {
            var reservations = await _reservationRepository
                .GetAllListAsync(r => r.Status == "Pending"
                                   && r.ExpectedDate.Date < DateTime.Now.Date);
            foreach (var r in reservations)
            {
                r.Status = "Expired";
                await _reservationRepository.UpdateAsync(r);
            }
        }

        [AbpAuthorize]
        public async Task DeleteAsync(int id)
        {
            await _reservationRepository.DeleteAsync(id);
        }

        private BookReservationDto MapToDto(BookReservation reservation, Reader reader, Book book)
        {
            return new BookReservationDto
            {
                Id = reservation.Id,
                ReaderId = reservation.ReaderId,
                ReaderName = reader?.FullName,
                CardNumber = reader?.CardNumber,
                BookId = reservation.BookId,
                BookTitle = book?.Title,
                BookCover = book?.CoverImage,
                Quantity = reservation.Quantity,
                ReservationDate = reservation.ReservationDate,
                ExpectedDate = reservation.ExpectedDate,
                Status = reservation.Status,
                Note = reservation.Note
            };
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
