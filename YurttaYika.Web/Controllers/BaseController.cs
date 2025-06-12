using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Web.Extensions;

namespace YurttaYika.Web.Controllers;

/// <summary>
/// Base of the controllers that need a signed-in user; gives them the user and the JSON response shapes.
/// </summary>
[Authorize]
public abstract class BaseController : Controller
{
    protected int CurrentUserId
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;


    protected IActionResult OkResponse<T>(T data, string? message = null)
        => Ok(ApiResponseDto<T>.Success(data, HttpContext.GetTraceId(), message));


    protected IActionResult OkResponse<T>(PaginationResponseDto<T> page, string? message = null)
        => Ok(ApiResponseDto<IReadOnlyList<T>>.Success(page.Items, page.Pagination, HttpContext.GetTraceId(), message));


    protected IActionResult OkResponse(string? message = null)
        => Ok(ApiResponseDto<object>.Success(HttpContext.GetTraceId(), message));


    protected IActionResult CreatedResponse<T>(T data, string? message = null)
        => StatusCode(StatusCodes.Status201Created, ApiResponseDto<T>.Success(data, HttpContext.GetTraceId(), message));
}
