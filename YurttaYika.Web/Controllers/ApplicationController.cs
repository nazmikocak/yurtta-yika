using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The application of a student to a dormitory.
    /// </summary>
    [Authorize(Roles = nameof(UserRole.Student))]
    [Route("basvuru")]
    public sealed class ApplicationController : BaseController
    {
        private readonly IServiceManager _service;


        public ApplicationController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Application.GetFormAsync(UserId, ct);
            return View(response);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateApplicationRequestDto request, CancellationToken ct)
        {
            await _service.Application.CreateAsync(UserId, request, ct);
            return OkResponse("Başvurunuz yurt yönetimine gönderildi.");
        }
    }
}
