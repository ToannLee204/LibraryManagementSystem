using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BorrowTickets.Dto
{
    public class BorrowTicketDetailDto : EntityDto<int>
    {
        public int BorrowTicketId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }        // ← tên sách
        public string BookCover { get; set; }        // ← ảnh bìa
        public int Quantity { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
    }

    public class BorrowTicketDetailCreateInput
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;
    }

    public class BorrowTicketDetailReturnInput
    {
        [Required]
        public int DetailId { get; set; }

        public DateTime? ReturnDate { get; set; } = null;
    }
}
