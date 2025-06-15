using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The account of the signed-in user.
    /// </summary>
    [Route("hesabim")]
    public sealed class AccountController : BaseController
    {
        private readonly IServiceManager _service;


        public AccountController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var response = await _service.Account.GetAsync(UserId, ct);
            return View(response);
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAccountRequestDto request, CancellationToken ct)
        {
            await _service.Account.UpdateAsync(UserId, request, ct);

            // The menu shows the name in the cookie.
            var session = await _service.Auth.GetSessionAsync(UserId, ct);
            var authentication = await HttpContext.AuthenticateAsync();
            await RefreshUserCookieAsync(session!, authentication.Properties?.IsPersistent is true);

            return OkResponse("Bilgileriniz güncellendi.");
        }


        [HttpPut("oda")]
        public async Task<IActionResult> RequestRoomChange([FromBody] RequestRoomChangeRequestDto request, CancellationToken ct)
        {
            await _service.Account.RequestRoomChangeAsync(UserId, request, ct);
            return OkResponse("Oda değişikliği talebiniz yurt yönetimine iletildi.");
        }


        [HttpGet("sifre")]
        public async Task<IActionResult> Password(CancellationToken ct)
        {
            var response = await _service.Account.GetAsync(UserId, ct);
            return View(new ChangePasswordPageResponseDto { HasPassword = response.HasPassword });
        }


        [HttpPut("sifre")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request, CancellationToken ct)
        {
            await _service.Auth.ChangePasswordAsync(UserId, request, ct);
            return OkResponse("Şifreniz değiştirildi.");
        }
    }
}
