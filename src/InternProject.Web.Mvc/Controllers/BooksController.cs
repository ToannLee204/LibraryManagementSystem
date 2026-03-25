using Abp.Application.Services.Dto;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Books;
using InternProject.Library.Books.Dto;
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
    [Authorize(Roles = "Admin")]
    public class BooksController : InternProjectControllerBase
    {
        private readonly IBookAppService _bookAppService;

        public BooksController(IBookAppService bookAppService)
        {
            _bookAppService = bookAppService;
        }

        public IActionResult Index() => View();

        public async Task<ActionResult> Get(int id)
        {
            var book = await _bookAppService.GetAsync(new EntityDto<int>(id));
            return Json(book);
        }

        public IActionResult CreateModal() => PartialView("_CreateModal");

        [HttpPost]
        public async Task<ActionResult> Create(BookCreateInput input)
        {
            await _bookAppService.CreateAsync(input);
            return Json(new { success = true });
        }

        public async Task<ActionResult> EditModal(int id)
        {
            var book = await _bookAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", book);
        }

        [HttpPut]
        public async Task<ActionResult> UpdateInfo(BookUpdateInfoInput input)
        {
            await _bookAppService.UpdateInfoAsync(input);
            return Json(new { success = true });
        }

        [HttpPut]
        public async Task<ActionResult> UpdateCover(BookUpdateCoverInput input)
        {
            await _bookAppService.UpdateCoverAsync(input);
            return Json(new { success = true });
        }

        [HttpPut]
        public async Task<ActionResult> UpdateCategories(BookUpdateCategoriesInput input)
        {
            await _bookAppService.UpdateCategoriesAsync(input);
            return Json(new { success = true });
        }

        [HttpPut]
        public async Task<ActionResult> UpdateTotalBooks(BookUpdateTotalBooksInput input)
        {
            await _bookAppService.UpdateTotalBooksAsync(input);
            return Json(new { success = true });
        }


        private const long MaxFileSize = 5 * 1024 * 1024; // Ghan 5MB
        [HttpPost]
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

        [HttpPut]
        public async Task<ActionResult> RemoveCover(int id)
        {
            await _bookAppService.UpdateCoverAsync(new BookUpdateCoverInput
            {
                Id = id,
                CoverImage = null
            });
            return Json(new { success = true });
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _bookAppService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}