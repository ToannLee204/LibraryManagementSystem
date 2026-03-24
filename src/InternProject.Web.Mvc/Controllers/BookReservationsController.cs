using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using InternProject.Controllers;
using InternProject.Library;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [AbpMvcAuthorize]
    public class BookReservationsController : InternProjectControllerBase
    {
        private readonly IRepository<Reader, int> _readerRepository;

        // Tiêm IRepository của Reader vào đây
        public BookReservationsController(IRepository<Reader, int> readerRepository)
        {
            _readerRepository = readerRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy User đang đăng nhập và tìm Reader tương ứng
            var userId = AbpSession.UserId;
            var reader = await _readerRepository.FirstOrDefaultAsync(r => r.UserId == userId);

            // Gắn ReaderId vào ViewBag (Nếu là Admin test thì bạn có thể tạm fix cứng ID ở đây)
            ViewBag.ReaderId = reader != null ? reader.Id : 0;

            return View();
        }
        public IActionResult AdminIndex()
        {
            if (!User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
    }
}