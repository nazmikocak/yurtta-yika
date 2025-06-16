using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Service.Exceptions;
using YurttaYika.Web.Utilities;

namespace YurttaYika.Web.Controllers
{
    /// <summary>
    /// The pages open to everyone, and the error page.
    /// </summary>
    [AllowAnonymous]
    [Route("")]
    public sealed class HomeController : BaseController
    {
        [HttpGet]
        public IActionResult Index()
            => Redirect(User.Identity?.IsAuthenticated is true ? "/panel" : "/giris");


        [HttpGet("aydinlatma-metni")]
        public IActionResult Privacy()
            => View();


        // A failed request of any method is run again here, so the action has no HTTP method.
        [Route("hata/{statusCode:int:range(400,599)}")]
        [IgnoreAntiforgeryToken]
        public IActionResult Error([FromRoute] int statusCode)
        {
            var error = HttpContext.Items[typeof(ApiErrorDto)] as ApiErrorDto ?? new ApiErrorDto
            {
                Code = $"{ErrorCodes.Prefix}-{statusCode}",
                Message = statusCode switch
                {
                    StatusCodes.Status401Unauthorized => "Devam etmek için giriş yapın.",
                    StatusCodes.Status403Forbidden => "Bu işlem için yetkiniz bulunmuyor.",
                    StatusCodes.Status404NotFound => "Aradığınız sayfa kaldırılmış veya adresi değişmiş olabilir.",
                    StatusCodes.Status429TooManyRequests => "Çok fazla deneme yapıldı. Lütfen biraz bekleyip yeniden deneyin.",
                    _ => "Lütfen sayfayı yenileyip yeniden deneyin."
                }
            };

            Response.StatusCode = statusCode;

            var response = ApiResponseDto<object>.Fail(error, HttpContext.GetTraceId());
            if (Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                return new JsonResult(response);
            }

            return View(response);
        }
    }
}
