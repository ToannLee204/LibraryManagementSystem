//using Abp.AspNetCore.Mvc.Authorization;
//using InternProject.Controllers;
//using Microsoft.AspNetCore.Mvc;

//namespace InternProject.Web.Controllers;

//[AbpMvcAuthorize]
//public class HomeController : InternProjectControllerBase
//{

//    public ActionResult Index()
//    {
//        if (!AbpSession.UserId.HasValue)
//            return RedirectToAction("Login", "Account");
//        return RedirectToAction("Index", "Dashboard");
//    }
//}
using Abp.AspNetCore.Mvc.Authorization;
using InternProject.Authorization.Users;
using InternProject.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[AbpMvcAuthorize]
public class HomeController : InternProjectControllerBase
{
    private readonly UserManager _userManager;

    public HomeController(UserManager userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // chưa login → login
        if (!AbpSession.UserId.HasValue)
            return RedirectToAction("Login", "Account");

        var user = await _userManager.GetUserByIdAsync(AbpSession.UserId.Value);

        // 👉 Reader → vào thẳng ReaderPortal
        if (await _userManager.IsInRoleAsync(user, "Reader"))
        {
            return RedirectToAction("Index", "ReaderPortal");
        }

        // 👉 Admin → Dashboard
        return RedirectToAction("Index", "Dashboard");
    }
}