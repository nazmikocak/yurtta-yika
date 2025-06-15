using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The steps a student follows to book a machine.
    /// </summary>
    [Route("randevu-al")]
    [Authorize(Roles = nameof(UserRole.Student))]
    public sealed class AppointmentController : BaseController
    {
        private readonly IServiceManager _service;


        public AppointmentController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Appointment.GetBookingAsync(UserId, ct);
            // The home page tells where the application stands.
            return response.IsApproved ? View(response) : Redirect("/");
        }


        [HttpGet("{laundryRoomId:guid}/saatler")]
        public async Task<IActionResult> GetAvailability([FromRoute] Guid laundryRoomId, [FromQuery] AvailabilityFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAvailabilityAsync(UserId, laundryRoomId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("{laundryRoomId:guid}/yerlesim")]
        public async Task<IActionResult> GetLayout([FromRoute] Guid laundryRoomId, CancellationToken ct)
        {
            var response = await _service.Appointment.GetLayoutAsync(UserId, laundryRoomId, ct);
            return OkResponse(response);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.CreateAsync(UserId, request, ct);
            return CreatedResponse(response);
        }


        [HttpGet("tamamlandi")]
        public async Task<IActionResult> Completed([FromQuery] Guid id, [FromQuery] Guid? secondId, [FromQuery] bool isEmailSent, CancellationToken ct)
        {
            var tickets = new List<TicketResponseDto> { await _service.Appointment.GetTicketAsync(UserId, id, ct) };
            if (secondId is not null)
            {
                tickets.Add(await _service.Appointment.GetTicketAsync(UserId, secondId.Value, ct));
            }

            return View(new BookingCompletedResponseDto { Tickets = tickets, IsEmailSent = isEmailSent });
        }
    }
}
