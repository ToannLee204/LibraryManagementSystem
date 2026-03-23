using Abp.Domain.Entities.Auditing;
using System;

namespace InternProject.Library
{
    public class LibraryFine : FullAuditedEntity<int>
    {
        public int BorrowTicketDetailId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime? PaidDate { get; set; }
        public string Note { get; set; }
        public BorrowTicketDetail BorrowTicketDetail { get; set; }
    }
}