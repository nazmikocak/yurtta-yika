using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The machines of the manager's dormitory.
    /// </summary>
    [Route("makineler")]
    [Authorize(Roles = nameof(UserRole.DormitoryManager))]
    public sealed class MachineController : BaseController
    {
        private readonly IServiceManager _service;


        public MachineController(IServiceManager service)
        {
            _service = service;
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateMachineRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            var response = await _service.Machine.UpdateAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse(response, "Makine güncellendi.");
        }
    }
}
