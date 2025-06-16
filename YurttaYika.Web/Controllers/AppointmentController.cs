using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The bookings and tickets of the students, and the check-in at the laundry room.
    /// </summary>
    [Route("randevu-al")]
    public sealed class AppointmentController : BaseController
    {
        private readonly IServiceManager _service;


        public AppointmentController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Appointment.GetBookingAsync(UserId, ct);
            return response.IsApproved ? View(response) : Redirect("/panel");
        }


        [HttpGet("{laundryRoomId:guid}/saatler")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> GetAvailability([FromRoute] Guid laundryRoomId, [FromQuery] AvailabilityFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAvailabilityAsync(UserId, laundryRoomId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("{laundryRoomId:guid}/yerlesim")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> GetLayout([FromRoute] Guid laundryRoomId, CancellationToken ct)
        {
            var response = await _service.Appointment.GetLayoutAsync(UserId, laundryRoomId, ct);
            return OkResponse(response);
        }


        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.CreateAsync(UserId, request, ct);
            return CreatedResponse(response);
        }


        [HttpGet("tamamlandi")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Completed([FromQuery] Guid id, [FromQuery] Guid? secondId, [FromQuery] bool isEmailSent, CancellationToken ct)
        {
            var response = await _service.Appointment.GetCompletedAsync(UserId, id, secondId, isEmailSent, ct);
            return View(response);
        }


        [HttpGet("/biletlerim")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Upcoming([FromQuery] AppointmentFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAllAsync(UserId, isUpcoming: true, request, ct);
            return View(response);
        }


        [HttpGet("/biletlerim/gecmis")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Past([FromQuery] AppointmentFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAllAsync(UserId, isUpcoming: false, request, ct);
            return View(response);
        }


        [HttpGet("/biletlerim/{id:guid}")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Details([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Appointment.GetTicketAsync(UserId, id, ct);
            return View(response);
        }


        [HttpPost("/biletlerim/{id:guid}/iptal")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Cancel([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Appointment.CancelAsync(UserId, id, ct);
            return OkResponse("Randevunuz iptal edildi. Makine diğer öğrencilere açıldı.");
        }


        [HttpGet("/giris-dogrulama")]
        [Authorize(Roles = nameof(UserRole.LaundryAttendant))]
        public IActionResult CheckIn()
            => View();


        [HttpPost("/giris-dogrulama/bilet")]
        [Authorize(Roles = nameof(UserRole.LaundryAttendant))]
        [EnableRateLimiting("ticket")]
        public async Task<IActionResult> CheckTicket([FromBody] CheckTicketRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.CheckTicketAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpPost("/giris-dogrulama/{id:guid}/onayla")]
        [Authorize(Roles = nameof(UserRole.LaundryAttendant))]
        public async Task<IActionResult> ConfirmCheckIn([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Appointment.CheckInAsync(UserId, id, ct);
            return OkResponse(response, "Giriş onaylandı.");
        }


        [HttpGet("/randevular")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public IActionResult Manage()
            => View();


        [HttpGet("/randevular/liste")]
        [Authorize(Roles = $"{nameof(UserRole.DormitoryManager)},{nameof(UserRole.LaundryAttendant)}")]
        public async Task<IActionResult> GetAll([FromQuery] DormitoryAppointmentFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Appointment.GetAllByDormitoryAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("/randevular/{id:guid}")]
        [Authorize(Roles = $"{nameof(UserRole.DormitoryManager)},{nameof(UserRole.LaundryAttendant)}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Appointment.GetByIdAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPost("/randevular/{id:guid}/iptal")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> CancelByDormitory([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Appointment.CancelByDormitoryAsync(UserId, id, ct);
            return OkResponse("Randevu iptal edildi ve öğrenciye e-posta gönderildi.");
        }
    }
}
