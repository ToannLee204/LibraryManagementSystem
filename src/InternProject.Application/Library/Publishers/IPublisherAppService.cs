using Abp.Application.Services;
using Abp.Application.Services.Dto;
using InternProject.Library.Categories.Dto;
using InternProject.Library.Publishers.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InternProject.Library.Publishers
{
    public interface IPublisherAppService 
    {
        Task<PublisherDto> GetAsync(EntityDto<int> input);
        Task<PagedResultDto<PublisherDto>> GetListAsync(PublisherInput input);
        Task CreateAsync(PublisherCreateInput input);
        Task UpdateAsync(PublisherUpdateInput input);
        Task DeleteAsync(int id);
    }
}