using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Books;
using InternProject.Library.Books.Dto;
using InternProject.Library.Categories; 
using InternProject.Library.Categories.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            var categories = await _categoryAppService.GetListAsync(new CategoryInput());

            var books = await _bookAppService.GetListAsync(input);

            ViewBag.Categories = categories;
            ViewBag.Input = input;

            return View(books);
        }
    }
}