using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BorrowTickets
{
    public static class BorrowStatus
    {
        public const string Borrowing = "Borrowing";
        public const string Overdue = "Overdue";
        public const string Returned = "Returned";
        public const string ReturnedLate = "ReturnedLate";

        public const string Damaged = "Damaged";
        public const string Lost = "Lost";
    }
}
