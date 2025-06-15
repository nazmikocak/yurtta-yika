using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The pages open to everyone.
    /// </summary>
    [AllowAnonymous]
    [Route("")]
    public sealed class HomeController : BaseController
    {
        [HttpGet]
        public IActionResult Index()
            => Redirect(User.Identity?.IsAuthenticated is true ? "/panel" : "/giris");


        [HttpGet("aydinlatma-metni")]
        public IActionResult Privacy()
            => View();
    }
}
