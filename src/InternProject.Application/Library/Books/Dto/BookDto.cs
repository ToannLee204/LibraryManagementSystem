using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Books.Dto
{
    [AutoMapFrom(typeof(Book))]
    public class BookDto : EntityDto<int>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }   
        public int PublisherId { get; set; }
        public string PublisherName { get; set; }   
        public int PublishYear { get; set; }
        public int TotalBooks { get; set; }
        public string CoverImage { get; set; }
        public List<string> CategoryNames { get; set; } 
    }

    public class BookInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }
        public string Sorting { get; set; } = "Title Desc";
        public int? AuthorId { get; set; }      
        public int? PublisherId { get; set; }   
        public int? CategoryId { get; set; }

    }
    public class BookCreateInput
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; }
        public string Description { get; set; }
        [MaxLength(50)]
        public string ISBN { get; set; }
        [Required]
        public int AuthorId { get; set; }
        [Required]
        public int PublisherId { get; set; }
        public int PublishYear { get; set; }
        [Required]
        public int TotalBooks { get; set; }
        public string CoverImage { get; set; }
        public List<int> CategoryIds { get; set; } 
    }
    // Cập nhật thông tin cơ bản
    public class BookUpdateInfoInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }

        [MaxLength(50)]
        public string ISBN { get; set; }

        [Required]
        public int AuthorId { get; set; }

        [Required]
        public int PublisherId { get; set; }

        public int PublishYear { get; set; }
        public int TotalBooks { get;  set; }
    }

    // Cập nhật ảnh bìa
    public class BookUpdateCoverInput
    {
        [Required]
        public int Id { get; set; }
        public string CoverImage { get; set; }
    }

    // Cập nhật thể loại
    public class BookUpdateCategoriesInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public List<int> CategoryIds { get; set; }
    }

    // Cập nhật số lượng
    public class BookUpdateTotalBooksInput
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int TotalBooks { get; set; }
    }


}
