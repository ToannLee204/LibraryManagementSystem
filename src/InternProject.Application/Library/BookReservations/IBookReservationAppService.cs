using Abp.Application.Services.Dto;
using InternProject.Library.BookReservations.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.BookReservations
{
    public interface IBookReservationAppService
    {
        Task<BookReservationDto> GetAsync(EntityDto<int> input);
        Task<List<BookReservationDto>> GetListAsync(BookReservationInput input);
        Task CreateAsync(BookReservationCreateInput input);
        Task UpdateStatusAsync(BookReservationUpdateStatusInput input);
        Task UpdateExpiredAsync(); // Tự động hủy quá ngày hẹn
        Task DeleteAsync(int id);
    }
}
