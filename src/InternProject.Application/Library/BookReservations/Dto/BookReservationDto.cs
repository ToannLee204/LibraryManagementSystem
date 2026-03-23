using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BookReservations.Dto
{
    public class BookReservationDto : EntityDto<int>
    {
        public int ReaderId { get; set; }
        public string ReaderName { get; set; }
        public string CardNumber { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookCover { get; set; }
        public int Quantity { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime ExpectedDate { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
    }

    public class BookReservationInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }
        public string Status { get; set; }
        public int? ReaderId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class BookReservationCreateInput
    {
        [Required]
        public int ReaderId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        [Required]
        public DateTime ExpectedDate { get; set; }

        public string Note { get; set; }
    }

    public class BookReservationUpdateStatusInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } // Confirmed, Cancelled, Expired
    }
}
