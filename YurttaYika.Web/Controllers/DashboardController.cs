using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The page a user sees after signing in; every role has its own.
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
        public IActionResult Index()
            => RedirectToAction(UserRole switch
            {
                UserRole.SuperAdmin => nameof(SuperAdmin),
                UserRole.DormitoryManager => nameof(Manager),
                UserRole.LaundryAttendant => nameof(Attendant),
                _ => nameof(Student)
            });


        [HttpGet("sistem")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> SuperAdmin(CancellationToken ct)
        {
            var response = await _service.Dashboard.GetSuperAdminAsync(UserId, ct);
            return View(response);
        }


        [HttpGet("yonetici")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Manager(CancellationToken ct)
        {
            var response = await _service.Dashboard.GetManagerAsync(UserId, ct);
            return View(response);
        }


        [HttpGet("gorevli")]
        [Authorize(Roles = nameof(UserRole.LaundryAttendant))]
        public async Task<IActionResult> Attendant(CancellationToken ct)
        {
            var response = await _service.Dashboard.GetAttendantAsync(UserId, ct);
            return View(response);
        }


        [HttpGet("ogrenci")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Student(CancellationToken ct)
        {
            var response = await _service.Dashboard.GetStudentAsync(UserId, ct);
            return response.Membership is null ? Redirect("/basvuru") : View(response);
        }
    }
}
