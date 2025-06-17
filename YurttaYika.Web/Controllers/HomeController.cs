using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Logs;
using YurttaYika.Infrastructure.Settings;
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
            => View();


        [HttpGet("proje-hakkinda")]
        public IActionResult About()
            => View();


        [HttpGet("aydinlatma-metni")]
        public IActionResult Privacy()
            => View();


        [HttpGet("kullanim-kosullari")]
        public IActionResult Terms()
            => View();


        [HttpGet("cerezler")]
        public IActionResult Cookies()
            => View();


        [HttpGet("robots.txt")]
        public IActionResult Robots()
        {
            Response.ContentType = "text/plain; charset=utf-8";
            return View();
        }


        [HttpGet("sitemap.xml")]
        public IActionResult Sitemap()
        {
            Response.ContentType = "application/xml; charset=utf-8";
            return View();
        }


        [HttpGet("llms.txt")]
        public IActionResult Llms()
        {
            Response.ContentType = "text/plain; charset=utf-8";
            return View();
        }


        // Microsoft reads this file to confirm that the application belongs to this address; it expects a plain JSON type with a length.
        [HttpGet(".well-known/microsoft-identity-association.json")]
        public IActionResult MicrosoftIdentity([FromServices] IOptions<MicrosoftOAuthSettings> settings)
            => Content($$"""{"associatedApplications":[{"applicationId":"{{settings.Value.ClientId}}"}]}""", "application/json");


        // A failed request of any method is run again here, so the action has no HTTP method.
        [Route("hata/{statusCode:int:range(400,599)}")]
        [IgnoreAntiforgeryToken]
        public IActionResult Error([FromRoute] int statusCode, [FromServices] ILogger<HomeController> logger)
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

            // The exception handler has already logged the errors it hands over.
            if (!HttpContext.Items.ContainsKey(typeof(ApiErrorDto)))
            {
                switch (statusCode)
                {
                    case StatusCodes.Status429TooManyRequests:
                        logger.RequestThrottled(error.Code);
                        break;

                    case < StatusCodes.Status500InternalServerError:
                        logger.RequestRejected(error.Code);
                        break;

                    default:
                        logger.RequestFailed(null, error.Code);
                        break;
                }
            }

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
