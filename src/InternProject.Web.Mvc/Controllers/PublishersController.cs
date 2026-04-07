using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Publishers;
using InternProject.Library.Publishers.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [AbpMvcAuthorize("Pages.Publishers")]
    public class PublishersController : InternProjectControllerBase
    {
        private readonly IPublisherAppService _publisherAppService;

        public PublishersController(IPublisherAppService publisherAppService)
        {
            _publisherAppService = publisherAppService;
        }

        public IActionResult Index() => View();
        [AbpMvcAuthorize("Pages.Publishers.Edit")]
        public async Task<ActionResult> EditModal(int id)
        {
            var publisher = await _publisherAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", publisher);
        }

    }
}