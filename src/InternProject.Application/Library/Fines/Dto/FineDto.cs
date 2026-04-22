using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Fine.Dto
{
    public class FineDto : EntityDto<int>
    {
        public int BorrowTicketDetailId { get; set; }
        public string BookTitle { get; set; }
        public string ReaderName { get; set; }
        public string CardNumber { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }  // Unpaid, Paid
        public DateTime? PaidDate { get; set; }
        public string Note { get; set; }
        public DateTime CreationTime { get; set; }
    }

    public class FineInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }
        public string Status { get; set; }  // Unpaid, Paid
        public string Reason { get; set; }
        public string CardNumber { get; set; }
    }

    public class FinePayInput
    {
        [Required]
        public int Id { get; set; }
        public string Note { get; set; }
    }


}
