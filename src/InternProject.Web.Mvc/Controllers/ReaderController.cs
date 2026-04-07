using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Readers;
using InternProject.Library.Readers.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [AbpMvcAuthorize("Pages.Readers")]
    public class ReadersController : InternProjectControllerBase
    {
        private readonly IReaderAppService _readerAppService;

        public ReadersController(IReaderAppService readerAppService)
        {
            _readerAppService = readerAppService;
        }

        // GET - Trang chính
        public IActionResult Index() => View();

        // GET - Lấy 1 Reader theo Id
        public async Task<ActionResult> Get(int id)
        {
            var reader = await _readerAppService.GetAsync(new EntityDto<int>(id));
            return Json(reader);
        }

        // GET - Mở modal tạo mới
        [AbpMvcAuthorize("Pages.Readers.Create")]
        public IActionResult CreateModal()
        {
            return PartialView("_CreateModal");
        }

        // POST - Tạo mới
        [HttpPost]
        public async Task<ActionResult> Create(ReaderCreateInput input)
        {
            await _readerAppService.CreateAsync(input);
            return Json(new { success = true });
        }

        // GET - Mở modal cập nhật thông tin cá nhân
        public async Task<ActionResult> EditModal(int id)
        {
            var reader = await _readerAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_EditModal", reader);
        }

        // PUT - Cập nhật thông tin cá nhân
        [HttpPut]
        public async Task<ActionResult> UpdateInfo(ReaderUpdateInfoInput input)
        {
            await _readerAppService.UpdateInfoAsync(input);
            return Json(new { success = true });
        }

        // GET - Mở modal gia hạn thẻ
        public async Task<ActionResult> RenewModal(int id)
        {
            var reader = await _readerAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_RenewModal", reader);
        }

        // PUT - Gia hạn thẻ
        [HttpPut]
        public async Task<ActionResult> RenewCard(ReaderRenewCardInput input)
        {
            await _readerAppService.RenewCardAsync(input);
            return Json(new { success = true });
        }

        // PUT - Khóa / Mở thẻ
        [HttpPut]
        public async Task<ActionResult> ChangeStatus(ReaderChangeStatusInput input)
        {
            await _readerAppService.ChangeStatusAsync(input);
            return Json(new { success = true });
        }

        // DELETE - Xóa
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _readerAppService.DeleteAsync(id);
            return Json(new { success = true });
        }

    }
}