using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The students of the dormitory and their applications.
    /// </summary>
    [Route("ogrenciler")]
    [Authorize(Roles = nameof(UserRole.DormitoryManager))]
    public sealed class StudentController : BaseController
    {
        private readonly IServiceManager _service;


        public StudentController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Student.GetStatsAsync(UserId, ct);
            return View(response);
        }


        [HttpGet("liste")]
        public async Task<IActionResult> GetAll([FromQuery] StudentFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Student.GetAllAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("istatistik")]
        public async Task<IActionResult> GetStats(CancellationToken ct)
        {
            var response = await _service.Student.GetStatsAsync(UserId, ct);
            return OkResponse(response);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Student.GetByIdAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPost("{id:guid}/onayla")]
        public async Task<IActionResult> Approve([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Student.ApproveAsync(UserId, id, ct);
            return OkResponse("Başvuru onaylandı. Öğrenci artık randevu alabilir.");
        }


        [HttpPost("{id:guid}/reddet")]
        public async Task<IActionResult> Reject([FromRoute] Guid id, [FromBody] RejectApplicationRequestDto request, CancellationToken ct)
        {
            await _service.Student.RejectAsync(UserId, id, request, ct);
            return OkResponse("Başvuru reddedildi.");
        }


        [HttpPut("{id:guid}/oda")]
        public async Task<IActionResult> UpdateRoom([FromRoute] Guid id, [FromBody] UpdateStudentRoomRequestDto request, CancellationToken ct)
        {
            await _service.Student.UpdateRoomAsync(UserId, id, request, ct);
            return OkResponse("Oda numarası güncellendi.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.Student.DeleteAsync(UserId, id, cancelAppointments, ct);
            return OkResponse("Öğrenci yurttan çıkarıldı.");
        }
    }
}
