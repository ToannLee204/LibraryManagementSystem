using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;

namespace InternProject.Library
{
    public class BorrowTicketDetail : Entity<int>
    {
        public int BorrowTicketId { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime? ReturnDate { get; set; } 
        public string Status { get; set; }       

        // ForeignKey
        public BorrowTicket BorrowTicket { get; set; }
        public Book Book { get; set; }
    }
}