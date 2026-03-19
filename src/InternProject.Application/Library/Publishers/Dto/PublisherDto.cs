using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Publishers.Dto
{
    //[AutoMap(typeof(Publisher))]
    public class PublisherDto : EntityDto<int>
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public ICollection<Book> Books { get; set; }
        public int BookCount { get; set; }
    }

    public class PublisherInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set;}

        public string Sorting { get; set; } = "Name Desc";



    }

    public class PublisherCreateInput
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [MaxLength(150)]
        public string Address { get; set; }
        
    }

    public class PublisherUpdateInput
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [MaxLength(150)]
        public string Address { get; set; }
    }



}
