using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The machines of a dormitory.
    /// </summary>
    [Route("makineler")]
    public sealed class MachineController : BaseController
    {
        private readonly IServiceManager _service;


        public MachineController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        [Authorize(Roles = nameof(UserRole.LaundryAttendant))]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Machine.GetAllAsync(UserId, ct);
            return View(response);
        }


        [HttpGet("liste")]
        [Authorize(Roles = $"{nameof(UserRole.DormitoryManager)},{nameof(UserRole.LaundryAttendant)}")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var response = await _service.Machine.GetAllAsync(UserId, ct);
            return OkResponse(response);
        }


        [HttpPut("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateMachineRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            var response = await _service.Machine.UpdateAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse(response, "Makine güncellendi.");
        }
    }
}
