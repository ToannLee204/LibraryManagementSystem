using Abp.Application.Services;
using Abp.Application.Services.Dto;
using InternProject.Library.Books.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library.Books
{
    public interface IBookAppService
    {
        Task<BookDto> GetAsync(EntityDto<int> input);
        Task<ListResultDto<BookDto>> GetListAsync(BookInput input);
        Task CreateAsync(BookCreateInput input);
        Task UpdateInfoAsync(BookUpdateInfoInput input);          // Cập nhật thông tin cơ bản
        Task UpdateCoverAsync(BookUpdateCoverInput input);        // Cập nhật ảnh bìa
        Task UpdateCategoriesAsync(BookUpdateCategoriesInput input); // Cập nhật thể loại
        Task UpdateTotalBooksAsync(BookUpdateTotalBooksInput input);  // Cập nhật số lượng
        Task DeleteAsync(int id);
        Task RemoveCoverAsync(int id);

    }
}
