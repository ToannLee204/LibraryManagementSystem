using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using InternProject.Controllers;
using InternProject.Library;
using InternProject.Library.BorrowTickets;
using InternProject.Library.BorrowTickets.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Reader")]
    public class ReaderPortalController : InternProjectControllerBase
    {
        private readonly IRepository<Reader, int> _readerRepository;
        private readonly IBorrowTicketAppService _borrowTicketAppService;

        public ReaderPortalController(
            IRepository<Reader, int> readerRepository,
            IBorrowTicketAppService borrowTicketAppService)
        {
            _readerRepository = readerRepository;
            _borrowTicketAppService = borrowTicketAppService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = AbpSession.UserId;
            var reader = await _readerRepository
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (reader == null)
                return RedirectToAction("Index", "Home");

            return View(reader);
        }

        public async Task<IActionResult> TicketDetailModal(int id)
        {
            var userId = AbpSession.UserId;

            var reader = await _readerRepository
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (reader == null)
                return Content("Không tìm thấy độc giả");

            var ticket = await _borrowTicketAppService.GetAsync(new EntityDto<int>(id));

            //chỉ được xem phiếu của mình
            if (ticket.ReaderId != reader.Id)
                return Content("Không có quyền");

            return PartialView("_TicketDetailModal", ticket);
        }
    }
}