using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YurttaYika.Entity.DTOs.Requests;
using YurttaYika.Entity.Enums;
using YurttaYika.Service.Abstract;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// Registration, sign-in and the pages opened from the links in e-mails.
    /// </summary>
    [AllowAnonymous]
    [Route("")]
    public sealed class AuthController : BaseController
    {
        private const string StateCookie = "YurttaYika.OAuth";

        private readonly IServiceManager _service;


        public AuthController(IServiceManager service)
        {
            _service = service;
        }


        [HttpGet("giris")]
        public IActionResult LogIn([FromQuery] string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated is true)
            {
                return Redirect("/panel");
            }

            var response = _service.Auth.GetSignInPage();
            return View(Url.IsLocalUrl(returnUrl) ? response with { ReturnUrl = returnUrl! } : response);
        }


        [HttpPost("giris")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> LogIn([FromBody] LogInRequestDto request, CancellationToken ct)
        {
            var response = await _service.Auth.LogInEmailAsync(request, ct);
            await RefreshUserCookieAsync(response, request.RememberMe);
            return OkResponse();
        }


        [HttpGet("giris/{provider:regex(^(google|microsoft)$)}")]
        [EnableRateLimiting("auth")]
        public IActionResult LogInOAuth([FromRoute] ExternalProvider provider)
        {
            var response = _service.Auth.GetOAuthUrl(provider);
            Response.Cookies.Append(StateCookie, response.State, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromMinutes(10)
            });
            return Redirect(response.Url);
        }


        [HttpGet("giris/{provider:regex(^(google|microsoft)$)}/donus")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> OAuthCallback([FromRoute] ExternalProvider provider, [FromQuery] string? code, [FromQuery] string? state, CancellationToken ct)
        {
            var expectedState = Request.Cookies[StateCookie];
            Response.Cookies.Delete(StateCookie);

            var response = await _service.Auth.LogInOAuthAsync(provider, code, state, expectedState, ct);
            await RefreshUserCookieAsync(response, isPersistent: true);
            return Redirect("/panel");
        }


        [HttpPost("cikis")]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/giris");
        }


        [HttpGet("kayit")]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated is true)
            {
                return Redirect("/panel");
            }

            return View(new RegisterRequestDto());
        }


        [HttpPost("kayit")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken ct)
        {
            await _service.Auth.RegisterAsync(request, ct);
            return OkResponse();
        }


        [HttpGet("e-posta-dogrula")]
        public IActionResult VerifyEmail([FromQuery] string? token)
            => View(new VerifyEmailRequestDto { Token = token ?? string.Empty });


        [HttpPost("e-posta-dogrula")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequestDto request, CancellationToken ct)
        {
            await _service.Auth.VerifyEmailAsync(request, ct);
            return OkResponse("E-posta adresiniz doğrulandı. Giriş yapabilirsiniz.");
        }


        [HttpPost("e-posta-dogrula/yeniden-gonder")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationRequestDto request, CancellationToken ct)
        {
            await _service.Auth.ResendVerificationEmailAsync(request, ct);
            return OkResponse("Doğrulama bağlantısı yeniden gönderildi. Gelen kutunuzu kontrol edin.");
        }


        [HttpGet("sifremi-unuttum")]
        public IActionResult ForgotPassword()
            => View(new ForgotPasswordRequestDto());


        [HttpPost("sifremi-unuttum")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request, CancellationToken ct)
        {
            await _service.Auth.ForgotPasswordAsync(request, ct);
            return OkResponse("Bu adrese kayıtlı bir hesap varsa şifre yenileme bağlantısı gönderildi.");
        }


        [HttpGet("sifre-yenile")]
        public IActionResult ResetPassword([FromQuery] string? token)
            => View(new ResetPasswordRequestDto { Token = token ?? string.Empty });


        [HttpPost("sifre-yenile")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request, CancellationToken ct)
        {
            await _service.Auth.ResetPasswordAsync(request, ct);
            return OkResponse("Şifreniz değiştirildi. Yeni şifrenizle giriş yapabilirsiniz.");
        }


        [HttpGet("davet")]
        public IActionResult AcceptInvitation([FromQuery] string? token)
            => View(new ResetPasswordRequestDto { Token = token ?? string.Empty });


        [HttpPost("davet")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> AcceptInvitation([FromBody] ResetPasswordRequestDto request, CancellationToken ct)
        {
            await _service.Auth.AcceptInvitationAsync(request, ct);
            return OkResponse("Şifreniz belirlendi. Giriş yapabilirsiniz.");
        }
    }
}
