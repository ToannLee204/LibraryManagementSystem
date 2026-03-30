using System.Collections.Generic;
using System.Linq;

namespace InternProject.Library.BorrowTickets
{
    public static class BorrowTicketHelper
    {
        public static string CalculateTicketStatus(List<BorrowTicketDetail> details)
        {
            // Đã trả
            if (details == null || !details.Any())
                return BorrowStatus.Returned;

            if (details.Any(d => d.Status == BorrowStatus.Lost))
                return BorrowStatus.Lost;

            if (details.Any(d => d.Status == BorrowStatus.Damaged))
                return BorrowStatus.Damaged;

            if (details.Any(d => d.Status == BorrowStatus.Overdue))
                return BorrowStatus.Overdue;

            if (details.Any(d => d.Status == BorrowStatus.Borrowing))
                return BorrowStatus.Borrowing;

            if (details.Any(d => d.Status == BorrowStatus.ReturnedLate))
                return BorrowStatus.ReturnedLate;

            return BorrowStatus.Returned;
        }
    }
}
