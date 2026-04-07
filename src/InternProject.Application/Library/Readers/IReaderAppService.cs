using Abp.Application.Services.Dto;
using InternProject.Library.Publishers.Dto;
using InternProject.Library.Readers.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Readers
{
    public interface IReaderAppService
    {
        Task<ReaderDto> GetAsync(EntityDto<int> input);
        Task<PagedResultDto<ReaderDto>> GetListAsync(ReaderInput input);
        Task CreateAsync(ReaderCreateInput input);
        Task UpdateInfoAsync(ReaderUpdateInfoInput input);    
        Task RenewCardAsync(ReaderRenewCardInput input);     
        Task ChangeStatusAsync(ReaderChangeStatusInput input);
        Task DeleteAsync(int id);


    }
}
