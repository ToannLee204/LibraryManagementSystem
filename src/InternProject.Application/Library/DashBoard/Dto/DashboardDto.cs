using System;
using System.Collections.Generic;

namespace InternProject.Library.Dashboard.Dto
{
    public class DashboardDto
    {
        // Thống kê tổng quan
        public int TotalBooks { get; set; }
        public int TotalReaders { get; set; }
        public int TotalBorrowing { get; set; }
        public int TotalOverdue { get; set; }

        // Biểu đồ
        public List<BookByCategoryDto> BooksByCategory { get; set; }
        public List<BorrowByMonthDto> BorrowsByMonth { get; set; }
        public List<TopBookDto> TopBooks { get; set; }

        // Danh sách cần xử lý
        public List<OverdueTicketDto> OverdueTickets { get; set; }
        public List<ExpiringReaderDto> ExpiringReaders { get; set; }
        public List<LowStockBookDto> LowStockBooks { get; set; }

        // Hoạt động gần đây
        public List<RecentActivityDto> RecentActivities { get; set; }
    }

    public class BookByCategoryDto
    {
        public string CategoryName { get; set; }
        public int Count { get; set; }
    }

    public class BorrowByMonthDto
    {
        public string Month { get; set; }
        public int Count { get; set; }
    }

    public class TopBookDto
    {
        public string BookTitle { get; set; }
        public string CoverImage { get; set; }
        public int BorrowCount { get; set; }
    }

    public class OverdueTicketDto
    {
        public int Id { get; set; }
        public string ReaderName { get; set; }
        public string CardNumber { get; set; }
        public DateTime DueDate { get; set; }
        public int OverdueDays { get; set; }
        public int BookCount { get; set; }
    }

    public class ExpiringReaderDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string CardNumber { get; set; }
        public DateTime CardExpiryDate { get; set; }
        public int DaysLeft { get; set; }
    }

    public class LowStockBookDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CoverImage { get; set; }
        public int TotalBooks { get; set; }
    }

    public class RecentActivityDto
    {
        public string Type { get; set; }       // Borrow, Return, NewReader, RenewCard
        public string Description { get; set; }
        public DateTime Time { get; set; }
    }
}