using InternProject.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternProject.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FinesController : InternProjectControllerBase 
    {

        public ActionResult Index()
        {
            return View();
        }
    }
}