using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using InternProject.Library;
using System.ComponentModel.DataAnnotations;

namespace InternProject.Library.Categories.Dto
{
    //[AutoMap(typeof(Category))]
    public class CategoryDto : EntityDto<int>
    {
        public string Name { get; set; }

        public string Description { get; set; }
        public int BookCount { get; set; }
    }
    public class CategoryInput : PagedAndSortedResultRequestDto
    {
        public string Search { get; set; }
        public string Sorting { get; set; } = "Name Desc";
    }
    public class CategoryCreateInput 
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string Description { get; set; }
    }
    public class CategoryUpdateInput
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(100)]
        public string Description { get; set; }
    }


}