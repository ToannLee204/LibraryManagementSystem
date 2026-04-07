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
    [AbpAuthorize("Pages.Categories")]
    public class CategoriesController : InternProjectControllerBase
    {
        private readonly ICategoryAppService _categoryAppService;

        public CategoriesController(ICategoryAppService categoryAppService)
        {
            _categoryAppService = categoryAppService;
        }

        // GET - Trang chính
        public IActionResult Index() => View();


        // GET - Mở modal chỉnh sửa
        public async Task<ActionResult> EditModal(int id)
        {
            var category = await _categoryAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", category);
        }


    }
}