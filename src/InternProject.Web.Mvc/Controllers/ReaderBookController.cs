using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Books;
using InternProject.Library.Books.Dto;
using InternProject.Library.Categories; 
using InternProject.Library.Categories.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Reader")]
    public class ReaderBookController : InternProjectControllerBase
    {
        private readonly IBookAppService _bookAppService;
        private readonly ICategoryAppService _categoryAppService;

        public ReaderBookController(
            IBookAppService bookAppService,
            ICategoryAppService categoryAppService) 
        {
            _bookAppService = bookAppService;
            _categoryAppService = categoryAppService;
        }

        public async Task<IActionResult> Index(BookInput input)
        {
            // Thiết lập mặc định nếu chưa có (ví dụ 10 cuốn 1 trang)
            if (input.MaxResultCount <= 0) input.MaxResultCount = 10;

            // Lấy danh sách thể loại nạp vào thanh cuộn (Lấy hết 1000 cái)
            var categoryResult = await _categoryAppService.GetListAsync(new CategoryInput { MaxResultCount = 1000 });

            // Lấy danh sách sách có phân trang
            var books = await _bookAppService.GetListAsync(input);

            ViewBag.Categories = categoryResult.Items.ToList(); // Móc Items ra để gán cho List trong View
            ViewBag.Input = input;

            return View(books);
        }
    }
}