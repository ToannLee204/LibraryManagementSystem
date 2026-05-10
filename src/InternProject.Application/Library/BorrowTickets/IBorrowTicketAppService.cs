using Abp.Application.Services.Dto;
using InternProject.Library.BorrowTickets.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BorrowTickets
{
    public interface IBorrowTicketAppService
    {
        // Phiếu mượn
        Task<BorrowTicketDto> GetAsync(EntityDto<int> input);
        Task<ListResultDto<BorrowTicketDto>> GetListAsync(BorrowTicketInput input);
        Task CreateAsync(BorrowTicketCreateInput input);
        Task ReturnAsync(BorrowTicketReturnInput input);
        Task UpdateOverdueAsync();
        Task DeleteAsync(int id);

        Task<List<BorrowTicketDetailDto>> GetDetailListAsync(int borrowTicketId);
        Task ReturnDetailAsync(BorrowTicketDetailReturnInput input);
        Task AddDetailAsync(int borrowTicketId, BorrowTicketDetailCreateInput input);
        Task RemoveDetailAsync(int detailId);
        Task ReportDamagedAsync(int detailId, decimal fineAmount, string note);
        Task ReportLostAsync(int detailId, decimal fineAmount, string note);

    }
}
