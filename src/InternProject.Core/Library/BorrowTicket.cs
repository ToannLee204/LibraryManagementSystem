using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;

namespace InternProject.Library
{
    public class BorrowTicket : FullAuditedEntity<int>
    {
        public int ReaderId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Note { get; set; }
        public string Status { get; set; } 

        public Reader Reader { get; set; }
        public ICollection<BorrowTicketDetail> BorrowTicketDetails { get; set; }
    }
}