using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Notifications.Dto
{
    public class NotificationDto : EntityDto<int>
    {
        public int ReaderId { get; set; }
        //public string ReaderName { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    //public class NotificationInput : PagedAndSortedResultRequestDto
    //{
    //    public int? ReaderId { get; set; }
    //    public bool? IsRead { get; set; }
    //    public string Type { get; set; }
    //}

    //public class NotificationCreateInput
    //{
    //    [Required]
    //    public int ReaderId { get; set; }

    //    [Required]
    //    public string Type { get; set; }

    //    [Required]
    //    public string Title { get; set; }

    //    [Required]
    //    public string Content { get; set; }
    //}
}
