using Abp.Application.Services;
using Abp.Application.Services.Dto;
using InternProject.Library.Authors.Dto;
using InternProject.Library.Categories.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InternProject.Library.Categories
{
    public interface ICategoryAppService 
    {
        Task<CategoryDto> GetAsync(EntityDto<int> input);
        Task<PagedResultDto<CategoryDto>> GetListAsync(CategoryInput input);
        Task CreateAsync(CategoryCreateInput input);
        Task UpdateAsync(CategoryUpdateInput input);
        Task DeleteAsync(int id);
    }
}