using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The applications, students and attendants of the dormitories.
    /// </summary>
    public sealed class DormitoryMembershipController : BaseController
    {
        private readonly IServiceManager _service;


        public DormitoryMembershipController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("/basvuru")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Application(CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetFormAsync(UserId, ct);
            return View(response);
        }


        [HttpPost("/basvuru")]
        [Authorize(Roles = nameof(UserRole.Student))]
        public async Task<IActionResult> Create([FromBody] CreateDormitoryMembershipRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.CreateAsync(UserId, request, ct);
            return OkResponse(response, "Başvurunuz yurt yönetimine gönderildi.");
        }


        [HttpPut("/hesabim/oda")]
        public async Task<IActionResult> RequestRoom([FromBody] RequestDormitoryMembershipRoomRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.RequestRoomAsync(UserId, request, ct);
            return OkResponse(response, "Oda değişikliği talebiniz yurt yönetimine iletildi.");
        }


        [HttpGet("/ogrenciler")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Students(CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetStudentStatsAsync(UserId, ct);
            return View(response);
        }


        [HttpGet("/ogrenciler/liste")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> GetAllStudents([FromQuery] StudentMembershipFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetAllStudentsAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("/ogrenciler/istatistik")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> GetStudentStats(CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetStudentStatsAsync(UserId, ct);
            return OkResponse(response);
        }


        [HttpGet("/ogrenciler/{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> GetStudent([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetStudentAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPost("/ogrenciler/{id:guid}/onayla")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Approve([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.ApproveAsync(UserId, id, ct);
            return OkResponse(response, "Başvuru onaylandı. Öğrenci artık randevu alabilir.");
        }


        [HttpPost("/ogrenciler/{id:guid}/reddet")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Reject([FromRoute] Guid id, [FromBody] RejectDormitoryMembershipRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.RejectAsync(UserId, id, request, ct);
            return OkResponse(response, "Başvuru reddedildi.");
        }


        [HttpPut("/ogrenciler/{id:guid}/oda")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> UpdateRoom([FromRoute] Guid id, [FromBody] UpdateDormitoryMembershipRoomRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.UpdateRoomAsync(UserId, id, request, ct);
            return OkResponse(response, "Oda numarası güncellendi.");
        }


        [HttpDelete("/ogrenciler/{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> DeleteStudent([FromRoute] Guid id, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.DormitoryMembership.DeleteStudentAsync(UserId, id, cancelAppointments, ct);
            return OkResponse("Öğrenci yurttan çıkarıldı.");
        }


        [HttpGet("/gorevliler")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public IActionResult Attendants()
            => View();


        [HttpGet("/gorevliler/liste")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> GetAllAttendants([FromQuery] AttendantMembershipFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetAllAttendantsAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpPost("/gorevliler")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> InviteAttendant([FromBody] InviteAttendantRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.InviteAttendantAsync(UserId, request, ct);
            return OkResponse(response, "Görevliye davet e-postası gönderildi.");
        }


        [HttpPost("/gorevliler/{id:guid}/davet")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> ResendInvitation([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.DormitoryMembership.ResendInvitationAsync(UserId, id, ct);
            return OkResponse("Davet yeniden gönderildi.");
        }


        [HttpPut("/gorevliler/{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> UpdateAttendant([FromRoute] Guid id, [FromBody] UpdateAttendantRequestDto request, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.UpdateAttendantAsync(UserId, id, request, ct);
            return OkResponse(response, "Görevli güncellendi.");
        }


        [HttpDelete("/gorevliler/{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> DeleteAttendant([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.DormitoryMembership.DeleteAttendantAsync(UserId, id, ct);
            return OkResponse("Görevli silindi. Kimlik kartı artık geçersiz.");
        }


        [HttpGet("/gorevliler/{id:guid}/kart")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Card([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.GetCardAsync(UserId, id, ct);
            return View(response);
        }


        [HttpGet("/kart/{cardKey}")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> VerifyCard([FromRoute] string cardKey, CancellationToken ct)
        {
            var response = await _service.DormitoryMembership.VerifyCardAsync(cardKey, ct);
            return View(response);
        }
    }
}
