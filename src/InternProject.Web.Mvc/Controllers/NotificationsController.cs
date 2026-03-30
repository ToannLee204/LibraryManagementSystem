using Abp.Authorization;
using InternProject.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Reader")]
    public class NotificationsController : InternProjectControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
