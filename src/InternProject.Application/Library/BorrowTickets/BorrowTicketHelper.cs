using System.Collections.Generic;
using System.Linq;

namespace InternProject.Library.BorrowTickets
{
    public static class BorrowTicketHelper
    {
        public static string CalculateTicketStatus(IList<BorrowTicketDetail> details)
        {
            var closedStatuses = new[]
            {
                BorrowStatus.Returned,
                BorrowStatus.ReturnedLate,
                BorrowStatus.Damaged,
                BorrowStatus.Lost
            };

            // Tất cả đã xử lý xong
            if (details.All(d => closedStatuses.Contains(d.Status)))
            {
                return details.Any(d => d.Status == BorrowStatus.ReturnedLate)
                    ? BorrowStatus.ReturnedLate
                    : BorrowStatus.Returned;
            }

            // Có ít nhất 1 Overdue
            if (details.Any(d => d.Status == BorrowStatus.Overdue))
                return BorrowStatus.Overdue;

            return BorrowStatus.Borrowing;
        }
    }
}
