using Abp.Authorization;
using InternProject.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace InternProject.Web.Controllers
{
    [AbpAuthorize]
    public class NotificationsController : InternProjectControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
