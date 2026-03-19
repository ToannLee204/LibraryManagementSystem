using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using InternProject.Library;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace InternProject.Library.Authors.Dto
{
    [AutoMap(typeof(Author))]
    public class AuthorDto : EntityDto<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Book> Books { get; set; }
        public int BookCount { get; set; }
    }

    public class AuthorInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }
        public string Sorting { get; set; } = "Name Desc";
    }

    public class AuthorCreateInput
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(1000)]
        public string Description { get; set; }
    }

    public class AuthorUpdateInput
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(1000)]
        public string Description { get; set; }
    }
}