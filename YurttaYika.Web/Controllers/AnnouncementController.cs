using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// Announcements that the managers publish, and the list under the bell of every user.
    /// </summary>
    [Route("duyurular")]
    public sealed class AnnouncementController : BaseController
    {
        private readonly IServiceManager _service;


        public AnnouncementController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.DormitoryManager)}")]
        public IActionResult Index()
            => View();


        [HttpGet("liste")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.DormitoryManager)}")]
        public async Task<IActionResult> GetAll([FromQuery] AnnouncementFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.Announcement.GetAllAsync(UserId, request, ct);
            return OkResponse(response);
        }


        [HttpGet("{id:guid}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.DormitoryManager)}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.Announcement.GetByIdAsync(UserId, id, ct);
            return OkResponse(response);
        }


        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.DormitoryManager)}")]
        public async Task<IActionResult> Create([FromBody] CreateAnnouncementRequestDto request, CancellationToken ct)
        {
            var response = await _service.Announcement.CreateAsync(UserId, request, ct);
            return CreatedResponse(response, "Duyuru kaydedildi.");
        }


        [HttpPut("{id:guid}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.DormitoryManager)}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAnnouncementRequestDto request, CancellationToken ct)
        {
            var response = await _service.Announcement.UpdateAsync(UserId, id, request, ct);
            return OkResponse(response, "Duyuru güncellendi.");
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.DormitoryManager)}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.Announcement.DeleteAsync(UserId, id, ct);
            return OkResponse("Duyuru silindi.");
        }


        [HttpGet("bildirimler")]
        [Authorize]
        public async Task<IActionResult> GetNotifications(CancellationToken ct)
        {
            var response = await _service.Announcement.GetNotificationsAsync(UserId, ct);
            return OkResponse(response);
        }


        [HttpPost("bildirimler/okundu")]
        [Authorize]
        public async Task<IActionResult> ReadNotifications(CancellationToken ct)
        {
            await _service.Announcement.ReadNotificationsAsync(UserId, ct);
            return OkResponse();
        }
    }
}
