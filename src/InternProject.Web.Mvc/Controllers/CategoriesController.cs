using Abp.Application.Services.Dto;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Categories;
using InternProject.Library.Categories.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : InternProjectControllerBase
    {
        private readonly ICategoryAppService _categoryAppService;

        public CategoriesController(ICategoryAppService categoryAppService)
        {
            _categoryAppService = categoryAppService;
        }

        // GET - Trang chính
        public IActionResult Index() => View();

        // GET - Lấy 1 Category theo Id
        public async Task<ActionResult> Get(int id)
        {
            var category = await _categoryAppService.GetAsync(new EntityDto<int>(id));
            return Json(category);
        }

        // GET - Mở modal tạo mới
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal");
        }

        // POST - Tạo mới
        [HttpPost]
        public async Task<ActionResult> Create(CategoryCreateInput input)
        {
            await _categoryAppService.CreateAsync(input);
            return Json(new { success = true });
        }

        // GET - Mở modal chỉnh sửa
        public async Task<ActionResult> EditModal(int id)
        {
            var category = await _categoryAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", category);
        }

        // PUT - Cập nhật
        [HttpPut]
        public async Task<ActionResult> Update(CategoryUpdateInput input)
        {
            await _categoryAppService.UpdateAsync(input);
            return Json(new { success = true });
        }

        // DELETE - Xóa
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _categoryAppService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}