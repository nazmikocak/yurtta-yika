using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// All accounts of the system, and the account of the signed-in user.
    /// </summary>
    [Route("kullanicilar")]
    public sealed class UserController : BaseController
    {
        private readonly IServiceManager _service;


        public UserController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public IActionResult Index()
            => View();


        [HttpGet("liste")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> GetAll([FromQuery] UserFilterRequestDto request, CancellationToken ct)
        {
            var response = await _service.User.GetAllAsync(request, ct);
            return OkResponse(response);
        }


        [HttpPut("{id:guid}/durum")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> UpdateActive([FromRoute] Guid id, [FromBody] UpdateUserActiveRequestDto request, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            var response = await _service.User.UpdateActiveAsync(UserId, id, request, cancelAppointments, ct);
            return OkResponse(response, request.IsActive is true ? "Hesap açıldı." : "Hesap kapatıldı.");
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> Delete([FromRoute] Guid id, [FromQuery] bool cancelAppointments, CancellationToken ct)
        {
            await _service.User.DeleteAsync(UserId, id, cancelAppointments, ct);
            return OkResponse("Hesap silindi.");
        }


        [HttpGet("/hesabim")]
        public async Task<IActionResult> Account(CancellationToken ct)
        {
            var response = await _service.User.GetAccountAsync(UserId, ct);
            return View(response);
        }


        [HttpPut("/hesabim")]
        public async Task<IActionResult> UpdateAccount([FromBody] UpdateUserAccountRequestDto request, CancellationToken ct)
        {
            var response = await _service.User.UpdateAccountAsync(UserId, request, ct);

            // The menu shows the name in the cookie.
            var session = await _service.Auth.GetSessionAsync(UserId, ct);
            var authentication = await HttpContext.AuthenticateAsync();
            await RefreshUserCookieAsync(session!, authentication.Properties?.IsPersistent is true);

            return OkResponse(response, "Bilgileriniz güncellendi.");
        }


        [HttpGet("/hesabim/sifre")]
        public async Task<IActionResult> Password(CancellationToken ct)
        {
            var response = await _service.User.GetAccountAsync(UserId, ct);
            return View(new ChangePasswordPageResponseDto { HasPassword = response.HasPassword });
        }


        [HttpPut("/hesabim/sifre")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request, CancellationToken ct)
        {
            await _service.Auth.ChangePasswordAsync(UserId, request, ct);
            return OkResponse("Şifreniz değiştirildi.");
        }
    }
}
