using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The bookings of a student and their tickets.
    /// </summary>
    [Route("biletlerim")]
    [Authorize(Roles = nameof(UserRole.Student))]
    public sealed class TicketController : BaseController
    {
        private readonly IServiceManager _service;


        public TicketController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] AppointmentFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAllAsync(UserId, request with { IsUpcoming = true }, ct);
            return View(response);
        }


        [HttpGet("gecmis")]
        public async Task<IActionResult> Past([FromQuery] AppointmentFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAllAsync(UserId, request with { IsUpcoming = false }, ct);
            return View(response);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Details([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Appointment.GetTicketAsync(UserId, id, ct);
            return View(response);
        }


        [HttpPost("{id:guid}/iptal")]
        public async Task<IActionResult> Cancel([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Appointment.CancelAsync(UserId, id, ct);
            return OkResponse("Randevunuz iptal edildi. Makine diğer öğrencilere açıldı.");
        }
    }
}
