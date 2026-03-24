using Abp.Authorization;
using InternProject.Controllers;
using InternProject.Library.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : InternProjectControllerBase
    {
        private readonly IDashboardAppService _dashboardAppService;

        public DashboardController(IDashboardAppService dashboardAppService)
        {
            _dashboardAppService = dashboardAppService;
        }

        public IActionResult Index() => View();

        public async Task<ActionResult> GetDashboard()
        {
            var data = await _dashboardAppService.GetDashboardAsync();
            return Json(data);
        }
    }
}