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

        // Action 1: Load trang lần đầu tiên
        public async Task<IActionResult> Index(BookInput input)
        {
            if (input.MaxResultCount <= 0) input.MaxResultCount = 10;

            var categoryResult = await _categoryAppService.GetListAsync(new CategoryInput { MaxResultCount = 1000 });
            var books = await _bookAppService.GetListAsync(input);

            ViewBag.Categories = categoryResult.Items.ToList();
            ViewBag.Input = input;

            return View(books);
        }

        // Action 2: Dành riêng cho AJAX gọi ngầm để lấy danh sách sách mới
        public async Task<IActionResult> SearchBookGrid(BookInput input)
        {
            if (input.MaxResultCount <= 0) input.MaxResultCount = 10;

            var books = await _bookAppService.GetListAsync(input);
            ViewBag.Input = input;

            return PartialView("_BookGrid", books);
        }
    }
}