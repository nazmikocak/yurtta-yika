using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The first page after signing in and the pages open to everyone.
    /// </summary>
    [Route("")]
    public sealed class HomeController : BaseController
    {
        private readonly IServiceManager _service;


        public HomeController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Account.GetHomeAsync(UserId, ct);
            if (response.Role is UserRole.Student && response.Membership is null)
            {
                return Redirect("/basvuru");
            }

            return View(response);
        }


        [AllowAnonymous]
        [HttpGet("aydinlatma-metni")]
        public IActionResult Privacy()
            => View();
    }
}
