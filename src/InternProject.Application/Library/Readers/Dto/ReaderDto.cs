using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Readers.Dto
{
    //[AutoMap(typeof(Reader))]
    public class ReaderDto : EntityDto<int>
    {
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string IdCard { get; set; }
        public string CardNumber { get; set; }
        public DateTime CardIssuedDate { get; set; }
        public DateTime CardExpiryDate { get; set; }

        public bool IsActive { get; set; }
    }

    public class ReaderInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }
        public string Sorting { get; set; } = "Name Desc";
        public string Status { get; set; }

    }

    public class ReaderCreateInput
    {
        [Required]
        [MaxLength(30)]
        public string FullName { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        [Required]
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }
        [MaxLength(100)]
        public string Address { get; set; }
        [Required]
        [MaxLength(20)]
        public string IdCard { get; set; }
        //[Required]
        //[MaxLength(20)]
        //public string CardNumber { get; set; }
        //public DateTime CardIssuedDate { get; set; }
        public DateTime CardExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }

    // Cập nhật thông tin cá nhân
    public class ReaderUpdateInfoInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string FullName { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        [Required]
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }
        [Required]
        [MaxLength(20)]
        public string IdCard { get; set; }
    }

    // Gia hạn thẻ
    public class ReaderRenewCardInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public DateTime CardExpiryDate { get; set; } 
    }

    // Kích hoạt / Khóa thẻ
    public class ReaderChangeStatusInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }


}
