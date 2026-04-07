using Abp.Application.Services.Dto;
using InternProject.Library.Authors.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAuthorAppService
{
    Task<AuthorDto> GetAsync(EntityDto<int> input);
    Task<PagedResultDto<AuthorDto>> GetListAsync(AuthorInput input);
    Task CreateAsync(AuthorCreateInput input);
    Task UpdateAsync(AuthorUpdateInput input);
    Task DeleteAsync(int id);
}