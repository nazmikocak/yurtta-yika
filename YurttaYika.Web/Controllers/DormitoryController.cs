using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The dormitories and their managers.
    /// </summary>
    [Route("yurtlar")]
    [Authorize(Roles = nameof(UserRole.SuperAdmin))]
    public sealed class DormitoryController : BaseController
    {
        private readonly IServiceManager _service;


        public DormitoryController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Dormitory.GetStatsAsync(ct);
            return View(response);
        }


        [HttpGet("liste")]
        public async Task<IActionResult> GetAll([FromQuery] DormitoryFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dormitory.GetAllAsync(request, ct);
            return OkResponse(response);
        }


        [HttpGet("istatistik")]
        public async Task<IActionResult> GetStats(CancellationToken ct)
        {
            var response = await _service.Dormitory.GetStatsAsync(ct);
            return OkResponse(response);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Dormitory.GetByIdAsync(id, ct);
            return OkResponse(response);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDormitoryRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dormitory.CreateAsync(request, ct);
            return OkResponse(response, "Yurt kaydedildi.");
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateDormitoryRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dormitory.UpdateAsync(id, request, ct);
            return OkResponse(response, "Yurt güncellendi.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Dormitory.DeleteAsync(id, ct);
            return OkResponse("Yurt silindi.");
        }


        [HttpPost("{id:guid}/yonetici")]
        public async Task<IActionResult> InviteManager([FromRoute] Guid id, [FromBody] InviteManagerRequestDto request, CancellationToken ct)
        {
            var response = await _service.Dormitory.InviteManagerAsync(id, request, ct);
            return OkResponse(response, "Yöneticiye davet e-postası gönderildi.");
        }


        [HttpPost("{id:guid}/yonetici/davet")]
        public async Task<IActionResult> ResendInvitation([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Dormitory.ResendInvitationAsync(id, ct);
            return OkResponse("Davet yeniden gönderildi.");
        }


        [HttpGet("/konum/yurtlar")]
        [AllowAnonymous]
        public async Task<IActionResult> GetLookups([FromQuery] Guid districtId, CancellationToken ct)
        {
            var response = await _service.Dormitory.GetLookupsAsync(districtId, ct);
            return OkResponse(response);
        }
    }
}
