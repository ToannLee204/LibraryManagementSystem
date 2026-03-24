using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;

namespace InternProject.Library
{
    public class Reader : FullAuditedEntity<int>
    {
        public string FullName { get; set; }        // Họ tên
        public DateTime DateOfBirth { get; set; }     // Ngày sinh
        public string Gender { get; set; }          // Giới tính
        public string Email { get; set; }           // Email
        public string PhoneNumber { get; set; }     // Số điện thoại
        public string Address { get; set; }         // Địa chỉ
        public string IdCard { get; set; }          // CCCD/CMND

        // Thông tin thẻ thư viện
        public string CardNumber { get; set; }      // Mã số thẻ
        public DateTime CardIssuedDate { get; set; } // Ngày cấp thẻ
        public DateTime CardExpiryDate { get; set; } // Ngày hết hạn thẻ
        public bool IsActive { get; set; }

        public ICollection<BorrowTicket> BorrowTickets { get; set; }

        public long? UserId { get; set; }
    }
}