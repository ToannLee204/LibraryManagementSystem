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
    [AbpAuthorize("Pages.Authors")]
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



        // GET - Mở modal chỉnh sửa
        [AbpAuthorize("Pages.Authors.Edit")]
        public async Task<ActionResult> EditModal(int id)
        {
            var author = await _authorAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", author);
        }


    }
}