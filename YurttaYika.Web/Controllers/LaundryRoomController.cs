using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The laundry rooms of the manager's dormitory: their rules, closed days and drawing.
    /// </summary>
    [Route("camasirhaneler")]
    [Authorize(Roles = nameof(UserRole.DormitoryManager))]
    public sealed class LaundryRoomController : BaseController
    {
        private readonly IServiceManager _service;


        public LaundryRoomController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("liste")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var response = await _service.LaundryRoom.GetAllAsync(UserId, ct);
            return OkResponse(response);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLaundryRoomRequestDto request, CancellationToken ct)
        {
            await _service.LaundryRoom.CreateAsync(UserId, request, ct);
            return OkResponse("Çamaşırhane kaydedildi.");
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateLaundryRoomRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.LaundryRoom.UpdateAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse("Çamaşırhane güncellendi.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.LaundryRoom.DeleteAsync(UserId, id, cancelAppointments, ct);
            return OkResponse("Çamaşırhane silindi.");
        }


        [HttpGet("{id:guid}/kurallar")]
        public async Task<IActionResult> Rules([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.LaundryRoom.GetRulesAsync(UserId, id, ct);
            return View(response);
        }


        [HttpPut("{id:guid}/kurallar")]
        public async Task<IActionResult> UpdateRules([FromRoute] Guid id, [FromBody] UpdateLaundryRoomRulesRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.LaundryRoom.UpdateRulesAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse("Kurallar kaydedildi. Yeni randevularda geçerli olacak.");
        }


        [HttpGet("{id:guid}/kapali-gunler")]
        public async Task<IActionResult> GetAllClosures([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.LaundryRoom.GetAllClosuresAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPost("{id:guid}/kapali-gunler")]
        public async Task<IActionResult> CreateClosure([FromRoute] Guid id, [FromBody] CreateLaundryRoomClosureRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.LaundryRoom.CreateClosureAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse("Kapalı gün eklendi.");
        }


        [HttpDelete("{id:guid}/kapali-gunler/{closureId:guid}")]
        public async Task<IActionResult> DeleteClosure([FromRoute] Guid id, [FromRoute] Guid closureId, CancellationToken ct)
        {
            await _service.LaundryRoom.DeleteClosureAsync(UserId, id, closureId, ct);
            return OkResponse("Gün yeniden açıldı.");
        }


        [HttpGet("{id:guid}/yerlesim")]
        public async Task<IActionResult> Layout([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.LaundryRoom.GetLayoutAsync(UserId, id, ct);
            return View(response);
        }


        [HttpGet("{id:guid}/yerlesim/ogeler")]
        public async Task<IActionResult> GetLayout([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.LaundryRoom.GetLayoutAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPut("{id:guid}/yerlesim")]
        public async Task<IActionResult> UpdateLayout([FromRoute] Guid id, [FromBody] UpdateLayoutRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.LaundryRoom.UpdateLayoutAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse("Yerleşim kaydedildi. Öğrenciler yeni düzeni görecek.");
        }
    }
}
