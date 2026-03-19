using InternProject.Library.BorrowTickets.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BorrowTickets
{
    public interface IBorrowTicketDetailAppService
    {
        Task<List<BorrowTicketDetailDto>> GetDetailListAsync(int borrowTicketId);
        Task ReturnDetailAsync(BorrowTicketDetailReturnInput input);
        Task AddDetailAsync(int borrowTicketId, BorrowTicketDetailCreateInput input);
        Task RemoveDetailAsync(int detailId);
    }
}
