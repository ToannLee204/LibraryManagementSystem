using Abp.Application.Services.Dto;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Authors;
using InternProject.Library.Authors.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuthorsController : InternProjectControllerBase
    {
        private readonly IAuthorAppService _authorAppService;

        public AuthorsController(IAuthorAppService authorAppService)
        {
            _authorAppService = authorAppService;
        }

        // GET - Trang chính
        public IActionResult Index()
        {
            return View();
        }

        // GET - Lấy danh sách
        public async Task<ActionResult> GetList(AuthorInput input)
        {
            var result = await _authorAppService.GetListAsync(input);
            return Json(result);
        }

        // GET - Lấy 1 Author theo Id
        public async Task<ActionResult> Get(int id)
        {
            var author = await _authorAppService.GetAsync(new EntityDto<int>(id));
            return Json(author);
        }

        // GET - Mở modal tạo mới
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal");
        }

        // POST - Tạo mới
        [HttpPost]
        public async Task<ActionResult> Create(AuthorCreateInput input)
        {
            await _authorAppService.CreateAsync(input);
            return Json(new { success = true });
        }

        // GET - Mở modal chỉnh sửa
        public async Task<ActionResult> EditModal(int id)
        {
            var author = await _authorAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", author);
        }

        // PUT
        [HttpPut]
        public async Task<ActionResult> Update(AuthorUpdateInput input)
        {
            await _authorAppService.UpdateAsync(input);
            return Json(new { success = true });
        }

        // DELETE 
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _authorAppService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}