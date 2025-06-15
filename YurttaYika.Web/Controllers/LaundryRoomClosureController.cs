using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The days a laundry room is closed.
    /// </summary>
    [Route("camasirhaneler/{laundryRoomId:guid}/kapali-gunler")]
    [Authorize(Roles = nameof(UserRole.DormitoryManager))]
    public sealed class LaundryRoomClosureController : BaseController
    {
        private readonly IServiceManager _service;


        public LaundryRoomClosureController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll([FromRoute] Guid laundryRoomId, CancellationToken ct)
        {
            var response = await _service.LaundryRoomClosure.GetAllAsync(UserId, laundryRoomId, ct);
            return OkResponse(response);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromRoute] Guid laundryRoomId, [FromBody] CreateLaundryRoomClosureRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            var response = await _service.LaundryRoomClosure.CreateAsync(UserId, laundryRoomId, request, cancelAppointments, ct);
            return OkResponse(response, "Kapalı gün eklendi.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid laundryRoomId, [FromRoute] Guid id, CancellationToken ct)
        {
            await _service.LaundryRoomClosure.DeleteAsync(UserId, laundryRoomId, id, ct);
            return OkResponse("Gün yeniden açıldı.");
        }
    }
}
