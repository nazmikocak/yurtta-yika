using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// Faults that the staff reports and the manager follows.
    /// </summary>
    [Route("arizalar")]
    public sealed class MachineFaultController : BaseController
    {
        private readonly IServiceManager _service;


        public MachineFaultController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public IActionResult Index()
            => View();


        [HttpGet("liste")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> GetAll([FromQuery] MachineFaultFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.MachineFault.GetAllAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.MachineFault.GetByIdAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.DormitoryManager)},{nameof(UserRole.LaundryAttendant)}")]
        public async Task<IActionResult> Create([FromBody] CreateMachineFaultRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            var response = await _service.MachineFault.CreateAsync(UserId, request, cancelAppointments, ct);
            return CreatedResponse(response, "Arıza bildirildi. Makine randevuya kapatıldı.");
        }


        [HttpPut("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.DormitoryManager))]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateMachineFaultRequestDto request, CancellationToken ct)
        {
            var response = await _service.MachineFault.UpdateAsync(UserId, id, request, ct);
            return OkResponse(response, "Arıza durumu güncellendi.");
        }
    }
}
