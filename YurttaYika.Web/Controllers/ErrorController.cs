using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Service.Exceptions;
using YurttaYika.Web.Extensions;
using YurttaYika.Web.Handlers;

namespace YurttaYika.Web.Controllers;

/// <summary>
/// Shows every failure that has no body of its own. A failed request of any method is run again here.
/// </summary>
[AllowAnonymous]
[IgnoreAntiforgeryToken]
[Route("hata")]
public sealed class ErrorController : Controller
{
    [Route("{statusCode:int:range(400,599)}")]
    public IActionResult Index([FromRoute] int statusCode)
    {
        var error = HttpContext.Items[typeof(ApiErrorDto)] as ApiErrorDto ?? new ApiErrorDto
        {
            Code = $"{ErrorCodes.Prefix}-{statusCode}",
            Message = ErrorMessages.GetMessage(statusCode)
        };

        Response.StatusCode = statusCode;

        if (Request.ExpectsJson())
        {
            return new JsonResult(ApiResponseDto<object>.Fail(error, HttpContext.GetTraceId()));
        }

        ViewData["Title"] = ErrorMessages.GetTitle(statusCode);
        ViewData["TraceId"] = HttpContext.GetTraceId();

        return View(error);
    }
}
