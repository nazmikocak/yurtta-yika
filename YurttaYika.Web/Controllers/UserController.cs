using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// All accounts of the system.
    /// </summary>
    [Route("kullanicilar")]
    [Authorize(Roles = nameof(UserRole.SuperAdmin))]
    public sealed class UserController : BaseController
    {
        private readonly IServiceManager _service;


        public UserController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public IActionResult Index()
            => View();


        [HttpGet("liste")]
        public async Task<IActionResult> GetAll([FromQuery] UserFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.User.GetAllAsync(request, ct);
            return OkResponse(response);
        }


        [HttpPut("{id:guid}/durum")]
        public async Task<IActionResult> UpdateActive([FromRoute] Guid id, [FromBody] UpdateUserActiveRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.User.UpdateActiveAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse(request.IsActive is true ? "Hesap açıldı." : "Hesap kapatıldı.");
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.User.DeleteAsync(UserId, id, cancelAppointments, ct);
            return OkResponse("Hesap silindi.");
        }
    }
}
