using Abp.Application.Services.Dto;
using InternProject.Controllers;
using InternProject.Library.Books;
using InternProject.Library.Books.Dto;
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

        [HttpPost]
        public async Task<ActionResult> UploadCover(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "Không có file!" });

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


        //private readonly IWebHostEnvironment _env;
        //private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        //[HttpPost]
        //public async Task<ActionResult> UploadCover(IFormFile file)
        //{
        //    // Validate null / rỗng
        //    if (file == null || file.Length == 0)
        //        return Json(new { success = false, message = "Không có file!" });

        //    // Validate kích thước
        //    if (file.Length > MaxFileSize)
        //        return Json(new { success = false, message = "File không được vượt quá 5MB!" });

        //    // Validate extension
        //    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        //    var extension = Path.GetExtension(file.FileName).ToLower();
        //    if (!allowedExtensions.Contains(extension))
        //        return Json(new { success = false, message = "Chỉ chấp nhận file ảnh (.jpg, .png, .webp)!" });

        //    // Validate magic bytes
        //    if (!await IsValidImageAsync(file))
        //        return Json(new { success = false, message = "File không hợp lệ!" });

        //    try
        //    {
        //        var folder = Path.Combine(_env.WebRootPath, "uploads", "books");
        //        if (!Directory.Exists(folder))
        //            Directory.CreateDirectory(folder);

        //        var fileName = $"{Guid.NewGuid()}{extension}";
        //        var filePath = Path.Combine(folder, fileName);

        //        await using var stream = new FileStream(filePath, FileMode.Create);
        //        await file.CopyToAsync(stream);

        //        return Json(new { success = true, path = $"/uploads/books/{fileName}" });
        //    }
        //    catch (Exception)
        //    {
        //        return Json(new { success = false, message = "Lỗi khi lưu file, vui lòng thử lại!" });
        //    }
        //}

        private static async Task<bool> IsValidImageAsync(IFormFile file)
        {
            var magicBytes = new Dictionary<string, byte[]>
                {
                    { ".jpg",  new byte[] { 0xFF, 0xD8, 0xFF } },
                    { ".jpeg", new byte[] { 0xFF, 0xD8, 0xFF } },
                    { ".png",  new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
                    { ".webp", new byte[] { 0x52, 0x49, 0x46, 0x46 } }
                };

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!magicBytes.TryGetValue(extension, out var expectedBytes)) return false;

            var buffer = new byte[expectedBytes.Length];
            var stream = file.OpenReadStream();
            await stream.ReadAsync(buffer, 0, buffer.Length);
            stream.Seek(0, SeekOrigin.Begin); // reset để CopyToAsync dùng lại

            return buffer.SequenceEqual(expectedBytes);
        }


        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _bookAppService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}