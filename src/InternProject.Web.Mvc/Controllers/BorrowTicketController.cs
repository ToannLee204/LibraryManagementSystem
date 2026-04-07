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
    [AbpAuthorize("Pages.Borrow")]
    public class BorrowTicketsController : InternProjectControllerBase
    {
        private readonly IBorrowTicketAppService _borrowTicketAppService;


        public BorrowTicketsController(
            IBorrowTicketAppService borrowTicketAppService
          )
        {
            _borrowTicketAppService = borrowTicketAppService;

        }

        // GET - Trang chính
        public IActionResult Index() => View();



        // GET - Mở modal tạo phiếu mượn
        public IActionResult CreateModal() => PartialView("_CreateModal");



        // GET - Mở modal xem chi tiết phiếu
        public async Task<ActionResult> DetailModal(int id)
        {
            var ticket = await _borrowTicketAppService.GetAsync(new EntityDto<int>(id));
            return PartialView("_DetailModal", ticket);
        }



        public async Task<ActionResult> GetDetailList(int borrowTicketId)
        {
            var details = await _borrowTicketAppService.GetDetailListAsync(borrowTicketId);
            return Json(details);
        }


    }
}