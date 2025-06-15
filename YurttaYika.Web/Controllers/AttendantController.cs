using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The laundry attendants of the dormitory and their cards.
    /// </summary>
    [Route("gorevliler")]
    [Authorize(Roles = nameof(UserRole.DormitoryManager))]
    public sealed class AttendantController : BaseController
    {
        private readonly IServiceManager _service;


        public AttendantController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public IActionResult Index()
            => View();


        [HttpGet("liste")]
        public async Task<IActionResult> GetAll([FromQuery] AttendantFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Attendant.GetAllAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpPost]
        public async Task<IActionResult> Invite([FromBody] InviteAttendantRequestDto request, CancellationToken ct)
        {
            await _service.Attendant.InviteAsync(UserId, request, ct);
            return OkResponse("Görevliye davet e-postası gönderildi.");
        }


        [HttpPost("{id:guid}/davet")]
        public async Task<IActionResult> ResendInvitation([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Attendant.ResendInvitationAsync(UserId, id, ct);
            return OkResponse("Davet yeniden gönderildi.");
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAttendantRequestDto request, CancellationToken ct)
        {
            await _service.Attendant.UpdateAsync(UserId, id, request, ct);
            return OkResponse("Görevli güncellendi.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Attendant.DeleteAsync(UserId, id, ct);
            return OkResponse("Görevli silindi. Kimlik kartı artık geçersiz.");
        }


        [HttpGet("{id:guid}/kart")]
        public async Task<IActionResult> Card([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Attendant.GetCardAsync(UserId, id, ct);
            return View(response);
        }


        [HttpGet("/kart/{cardKey}")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> VerifyCard([FromRoute] string cardKey, CancellationToken ct)
        {
            var response = await _service.Attendant.VerifyCardAsync(cardKey, ct);
            return View(response);
        }
    }
}
