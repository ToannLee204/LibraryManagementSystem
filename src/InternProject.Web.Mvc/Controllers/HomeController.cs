using Abp.AspNetCore.Mvc.Authorization;
using InternProject.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace InternProject.Web.Controllers;

[AbpMvcAuthorize]
public class HomeController : InternProjectControllerBase
{

    public ActionResult Index()
    {
        if (!AbpSession.UserId.HasValue)
            return RedirectToAction("Login", "Account");
        return RedirectToAction("Index", "Dashboard");
    }
}
