using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The contact form of the visitors and the messages that a super admin reads.
    /// </summary>
    [Route("mesajlar")]
    public sealed class ContactMessageController : BaseController
    {
        private readonly IServiceManager _service;


        public ContactMessageController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("/iletisim")]
        [AllowAnonymous]
        public IActionResult Create()
            => View();


        [HttpPost("/iletisim")]
        [AllowAnonymous]
        [EnableRateLimiting("contact")]
        public async Task<IActionResult> Create([FromBody] CreateContactMessageRequestDto request, CancellationToken ct)
        {
            await _service.ContactMessage.CreateAsync(request, ct);
            return OkResponse();
        }


        [HttpGet]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public IActionResult Index()
            => View();


        [HttpGet("liste")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> GetAll([FromQuery] ContactMessageFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.ContactMessage.GetAllAsync(request, ct);
            return OkResponse(response);
        }


        [HttpGet("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken ct)
        {
            var response = await _service.ContactMessage.GetByIdAsync(id, ct);
            return OkResponse(response);
        }


        [HttpPut("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateContactMessageRequestDto request, CancellationToken ct)
        {
            var response = await _service.ContactMessage.UpdateAsync(id, request, ct);
            return OkResponse(response, "Mesaj güncellendi.");
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
        {
            await _service.ContactMessage.DeleteAsync(id, ct);
            return OkResponse("Mesaj silindi.");
        }
    }
}
