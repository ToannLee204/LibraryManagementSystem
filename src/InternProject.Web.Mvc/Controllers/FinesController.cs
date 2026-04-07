using Abp.Authorization;
using InternProject.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternProject.Web.Controllers
{
    [AbpAuthorize("Pages.Fines.Pay")]
    public class FinesController : InternProjectControllerBase 
    {

        public ActionResult Index()
        {
            return View();
        }
    }
}