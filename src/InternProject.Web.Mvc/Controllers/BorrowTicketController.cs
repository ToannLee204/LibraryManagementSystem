using Abp.Application.Services.Dto;
using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.BorrowTickets;
using InternProject.Library.BorrowTickets.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BorrowTicketsController : InternProjectControllerBase
    {
        private readonly IBorrowTicketAppService _borrowTicketAppService;
        private readonly IBorrowTicketDetailAppService _borrowTicketDetailAppService;

        public BorrowTicketsController(
            IBorrowTicketAppService borrowTicketAppService,
            IBorrowTicketDetailAppService borrowTicketDetailAppService)
        {
            _borrowTicketAppService = borrowTicketAppService;
            _borrowTicketDetailAppService = borrowTicketDetailAppService;
        }

        // GET - Trang chính
        public IActionResult Index() => View();

        // GET - Lấy 1 phiếu mượn
        public async Task<ActionResult> Get(int id)
        {
            var ticket = await _borrowTicketAppService.GetAsync(new EntityDto<int>(id));
            return Json(ticket);
        }

        // GET - Mở modal tạo phiếu mượn
        public IActionResult CreateModal() => PartialView("_CreateModal");

        // POST - Tạo phiếu mượn
        [HttpPost]
        public async Task<ActionResult> Create(BorrowTicketCreateInput input)
        {
            await _borrowTicketAppService.CreateAsync(input);
            return Json(new { success = true });
        }

        // GET - Mở modal xem chi tiết phiếu
        public async Task<ActionResult> DetailModal(int id)
        {
            var ticket = await _borrowTicketAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_DetailModal", ticket);
        }

        // PUT - Trả toàn bộ phiếu
        [HttpPut]
        public async Task<ActionResult> Return(BorrowTicketReturnInput input)
        {
            await _borrowTicketAppService.ReturnAsync(input);
            return Json(new { success = true });
        }

        // PUT - Cập nhật quá hạn
        [HttpPut]
        public async Task<ActionResult> UpdateOverdue()
        {
            await _borrowTicketAppService.UpdateOverdueAsync();
            return Json(new { success = true });
        }

        // DELETE - Xóa phiếu
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            await _borrowTicketAppService.DeleteAsync(id);
            return Json(new { success = true });
        }

        // ========== DETAIL ==========

        // GET - Lấy danh sách chi tiết theo phiếu
        public async Task<ActionResult> GetDetailList(int borrowTicketId)
        {
            var details = await _borrowTicketDetailAppService.GetDetailListAsync(borrowTicketId);
            return Json(details);
        }

        // PUT - Trả từng cuốn riêng lẻ
        [HttpPut]
        public async Task<ActionResult> ReturnDetail(BorrowTicketDetailReturnInput input)
        {
            await _borrowTicketDetailAppService.ReturnDetailAsync(input);
            return Json(new { success = true });
        }

        // POST - Thêm sách vào phiếu
        [HttpPost]
        public async Task<ActionResult> AddDetail(int borrowTicketId, BorrowTicketDetailCreateInput input)
        {
            await _borrowTicketDetailAppService.AddDetailAsync(borrowTicketId, input);
            return Json(new { success = true });
        }

        // DELETE - Xóa sách khỏi phiếu
        [HttpDelete]
        public async Task<ActionResult> RemoveDetail(int detailId)
        {
            await _borrowTicketDetailAppService.RemoveDetailAsync(detailId);
            return Json(new { success = true });
        }
    }
}