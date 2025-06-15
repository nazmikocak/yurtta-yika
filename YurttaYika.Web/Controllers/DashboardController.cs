using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The page a user sees after signing in.
    /// </summary>
    [Route("panel")]
    public sealed class DashboardController : BaseController
    {
        private readonly IServiceManager _service;


        public DashboardController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Dashboard.GetAsync(UserId, ct);
            if (response.Role is UserRole.Student && response.Membership is null)
            {
                return Redirect("/basvuru");
            }

            return View(response);
        }
    }
}
