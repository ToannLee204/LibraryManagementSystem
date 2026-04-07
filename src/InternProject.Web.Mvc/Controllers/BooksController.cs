using Abp.Application.Services.Dto;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Books;
using InternProject.Library.Books.Dto;
using InternProject.Library.Categories;
using InternProject.Library.Publishers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [AbpAuthorize("Pages.Books.View")]
    public class BooksController : InternProjectControllerBase
    {
        private readonly IBookAppService _bookAppService;
        private readonly IAuthorAppService _authorService;
        private readonly IPublisherAppService _publisherService;
        private readonly ICategoryAppService _categoryService;

        public BooksController(
            IBookAppService bookAppService, 
            IAuthorAppService authorService,
            IPublisherAppService publisherService,
            ICategoryAppService categoryService
            )
        {
            _bookAppService = bookAppService;
            _authorService = authorService;
            _publisherService = publisherService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
 
            var authorInput = new InternProject.Library.Authors.Dto.AuthorInput { MaxResultCount = 1000 };
            var authors = await _authorService.GetListAsync(authorInput);

            var publisherInput = new InternProject.Library.Publishers.Dto.PublisherInput { MaxResultCount = 1000 };
            var publishers = await _publisherService.GetListAsync(publisherInput);

            var categoryInput = new InternProject.Library.Categories.Dto.CategoryInput { MaxResultCount = 1000 };
            var categories = await _categoryService.GetListAsync(categoryInput);

            var model = new BookIndexViewModel
            {

                Authors = authors.Items,
                Publishers = publishers.Items,
                Categories = categories.Items
            };

            return View(model);
        }

        [AbpAuthorize("Pages.Books.Edit")]
        public async Task<ActionResult> EditModal(int id)
        {
            var book = await _bookAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", book);
        }


        private const long MaxFileSize = 5 * 1024 * 1024; // Ghan 5MB
        [HttpPost]
        [AbpAuthorize("Pages.Books.Create")]
        public async Task<ActionResult> UploadCover(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Không có file!" });
            if (file.Length > MaxFileSize)
                return Json(new { success = false, message = "File không được vượt quá 5MB!" });
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!System.Array.Exists(allowedExtensions, e => e == extension))
                return Json(new { success = false, message = "Chỉ chấp nhận file ảnh!" });

            var fileName = $"{System.Guid.NewGuid()}{extension}";
            var folder = Path.Combine("wwwroot", "uploads", "books");
            var filePath = Path.Combine(folder, fileName);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Json(new { success = true, path = $"/uploads/books/{fileName}" });
        }

    }
}