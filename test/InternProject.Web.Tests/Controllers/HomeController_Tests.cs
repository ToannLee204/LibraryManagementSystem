using InternProject.Web.Controllers;
using Shouldly;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace InternProject.Web.Tests.Controllers
{
    public class HomeController_Tests : InternProjectWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {

            var response = await GetResponseAsync(
                GetUrl<HomeController>(nameof(HomeController.Index)),
                HttpStatusCode.Found
            );

            response.ShouldNotBeNull();
        }
    }
}