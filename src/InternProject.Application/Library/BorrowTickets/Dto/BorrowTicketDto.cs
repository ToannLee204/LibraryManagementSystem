using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using InternProject.Library;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InternProject.Library.BorrowTickets.Dto
{
    public class BorrowTicketDto : EntityDto<int>
    {
        public int ReaderId { get; set; }
        public string ReaderName { get; set; }       // ← tên độc giả
        public string CardNumber { get; set; }        // ← số thẻ độc giả
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
        public List<BorrowTicketDetailDto> Details { get; set; } // ← danh sách chi tiết
    }

    public class BorrowTicketInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }           // ← tìm theo tên độc giả, số thẻ
        public string Status { get; set; }           // ← lọc theo trạng thái
        public int? ReaderId { get; set; }           // ← lọc theo độc giả
        public DateTime? FromDate { get; set; }      // ← lọc từ ngày
        public DateTime? ToDate { get; set; }        // ← lọc đến ngày
    }

    public class BorrowTicketCreateInput
    {
        [Required]
        public int ReaderId { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public string Note { get; set; }

        [Required]
        public List<BorrowTicketDetailCreateInput> Details { get; set; }
    }

    public class BorrowTicketReturnInput
    {
        [Required]
        public int Id { get; set; }

        public string Note { get; set; }
    }




}