using Abp.Application.Services.Dto;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Publishers;
using InternProject.Library.Publishers.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PublishersController : InternProjectControllerBase
    {
        private readonly IPublisherAppService _publisherAppService;

        public PublishersController(IPublisherAppService publisherAppService)
        {
            _publisherAppService = publisherAppService;
        }

        public IActionResult Index() => View();

        public async Task<ActionResult> Get(int id)
        {
            var publisher = await _publisherAppService.GetAsync(new EntityDto<int>(id));
            return Json(publisher);
        }

        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal");
        }

        [HttpPost]
        public async Task<ActionResult> Create(PublisherCreateInput input)
        {
            await _publisherAppService.CreateAsync(input);
            return Json(new { success = true });
        }

        public async Task<ActionResult> EditModal(int id)
        {
            var publisher = await _publisherAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", publisher);
        }

        [HttpPut]
        public async Task<ActionResult> Update(PublisherUpdateInput input)
        {
            await _publisherAppService.UpdateAsync(input);
            return Json(new { success = true });
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _publisherAppService.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}