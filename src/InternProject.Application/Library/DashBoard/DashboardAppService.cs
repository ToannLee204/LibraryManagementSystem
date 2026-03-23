using Abp.Application.Services;
using Abp.Domain.Repositories;
using InternProject.Library.Dashboard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Library.Dashboard
{
    public class DashboardAppService : ApplicationService, IDashboardAppService
    {
        private readonly IRepository<Book, int> _bookRepository;
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IRepository<BorrowTicket, int> _borrowTicketRepository;
        private readonly IRepository<BorrowTicketDetail, int> _borrowTicketDetailRepository;
        private readonly IRepository<Category, int> _categoryRepository;
        private readonly IRepository<BookCategory, int> _bookCategoryRepository;

        public DashboardAppService(
            IRepository<Book, int> bookRepository,
            IRepository<Reader, int> readerRepository,
            IRepository<BorrowTicket, int> borrowTicketRepository,
            IRepository<BorrowTicketDetail, int> borrowTicketDetailRepository,
            IRepository<Category, int> categoryRepository,
            IRepository<BookCategory, int> bookCategoryRepository)
        {
            _bookRepository = bookRepository;
            _readerRepository = readerRepository;
            _borrowTicketRepository = borrowTicketRepository;
            _borrowTicketDetailRepository = borrowTicketDetailRepository;
            _categoryRepository = categoryRepository;
            _bookCategoryRepository = bookCategoryRepository;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var books = await _bookRepository.GetAllListAsync(b => !b.IsDeleted);
            var readers = await _readerRepository.GetAllListAsync();
            var tickets = await _borrowTicketRepository.GetAllListAsync();
            var details = await _borrowTicketDetailRepository.GetAllListAsync();
            var categories = await _categoryRepository.GetAllListAsync(p => !p.IsDeleted);
            var bookCategories = await _bookCategoryRepository.GetAllListAsync();

            return new DashboardDto
            {
                // Thống kê tổng quan
                TotalBooks = books.Sum(b => b.TotalBooks),
                TotalReaders = readers.Count,
                TotalBorrowing = tickets.Count(t => t.Status == "Borrowing"),
                TotalOverdue = tickets.Count(t => t.Status == "Overdue"),

                // Sách theo thể loại
                BooksByCategory = categories.Select(c => new BookByCategoryDto
                {
                    CategoryName = c.Name,
                    Count = bookCategories.Count(bc => bc.CategoryId == c.Id)
                }).Where(x => x.Count > 0).ToList(),

                // Mượn theo tháng (12 tháng gần nhất)
                BorrowsByMonth = Enumerable.Range(0, 12)
                    .Select(i => DateTime.Now.AddMonths(-11 + i))
                    .Select(month => new BorrowByMonthDto
                    {
                        Month = month.ToString("MM/yyyy"),
                        Count = tickets.Count(t =>
                            t.BorrowDate.Month == month.Month &&
                            t.BorrowDate.Year == month.Year)
                    }).ToList(),

                // Top 5 sách mượn nhiều nhất
                TopBooks = details
                    .GroupBy(d => d.BookId)
                    .Where(g => books.Any(b => b.Id == g.Key)) 
                    .Select(g => new TopBookDto
                    {
                        BookTitle = books.FirstOrDefault(b => b.Id == g.Key)?.Title,
                        CoverImage = books.FirstOrDefault(b => b.Id == g.Key)?.CoverImage,
                        BorrowCount = g.Sum(d => d.Quantity)
                    })
                    .OrderByDescending(x => x.BorrowCount)
                    .Take(5)
                    .ToList(),

                // Phiếu quá hạn
                OverdueTickets = tickets
                    .Where(t => t.Status == "Overdue")
                    .Select(t =>
                    {
                        var reader = readers.FirstOrDefault(r => r.Id == t.ReaderId);
                        var ticketDetails = details.Where(d => d.BorrowTicketId == t.Id).ToList();
                        return new OverdueTicketDto
                        {
                            Id = t.Id,
                            ReaderName = reader?.FullName,
                            CardNumber = reader?.CardNumber,
                            DueDate = t.DueDate,
                            OverdueDays = (int)(DateTime.Now.Date - t.DueDate.Date).TotalDays,
                            BookCount = ticketDetails.Sum(d => d.Quantity)
                        };
                    })
                    .OrderByDescending(x => x.OverdueDays)
                    .Take(5)
                    .ToList(),

                // Thẻ sắp hết hạn (30 ngày tới)
                ExpiringReaders = readers
                    .Where(r => r.IsActive &&
                                r.CardExpiryDate.Date >= DateTime.Now.Date &&
                                r.CardExpiryDate.Date <= DateTime.Now.AddDays(30).Date)
                    .Select(r => new ExpiringReaderDto
                    {
                        Id = r.Id,
                        FullName = r.FullName,
                        CardNumber = r.CardNumber,
                        CardExpiryDate = r.CardExpiryDate,
                        DaysLeft = (int)(r.CardExpiryDate.Date - DateTime.Now.Date).TotalDays
                    })
                    .OrderBy(x => x.DaysLeft)
                    .Take(5)
                    .ToList(),

                // Sách sắp hết (còn <= 5 cuốn)
                LowStockBooks = books
                    .Where(b => b.TotalBooks <= 5)
                    .Select(b => new LowStockBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        CoverImage = b.CoverImage,
                        TotalBooks = b.TotalBooks
                    })
                    .OrderBy(x => x.TotalBooks)
                    .Take(5)
                    .ToList(),

                // Hoạt động gần đây
                RecentActivities = tickets
                    .OrderByDescending(t => t.CreationTime)
                    .Take(10)
                    .Select(t =>
                    {
                        var reader = readers.FirstOrDefault(r => r.Id == t.ReaderId);
                        var bookCount = details
                            .Where(d => d.BorrowTicketId == t.Id)
                            .Sum(d => d.Quantity);
                        return new RecentActivityDto
                        {
                            Type = "Borrow",
                            Description = $"{reader?.FullName} mượn {bookCount} cuốn sách",
                            Time = t.CreationTime
                        };
                    }).ToList()
            };
        }
    }
}