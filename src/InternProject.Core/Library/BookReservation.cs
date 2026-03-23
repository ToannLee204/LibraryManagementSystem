using Abp.Domain.Entities.Auditing;
using System;

namespace InternProject.Library
{
    public class BookReservation : FullAuditedEntity<int>
    {
        public int ReaderId { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime ReservationDate { get; set; } 
        public DateTime ExpectedDate { get; set; }     
        public string Status { get; set; }             
        public string Note { get; set; }

        public Reader Reader { get; set; }
        public Book Book { get; set; }
    }
}
