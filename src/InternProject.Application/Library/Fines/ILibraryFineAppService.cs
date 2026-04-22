using Abp.Application.Services.Dto;
using InternProject.Library.Fine.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Fine
{
    public interface ILibraryFineAppService
    {
        Task<FineDto> GetAsync(EntityDto<int> input);
        Task<PagedResultDto<FineDto>> GetListAsync(FineInput input);
        //Task PayAsync(FinePayInput input);   
        //Task DeleteAsync(int id);
        Task<List<FineDto>> GetMyFinesAsync();
        Task ProcessPaymentSuccessAsync(long readerId);
    }
}
