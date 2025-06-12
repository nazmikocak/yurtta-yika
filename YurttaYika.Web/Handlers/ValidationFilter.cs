using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Service.Exceptions;
using YurttaYika.Web.Extensions;

namespace YurttaYika.Web.Handlers;

/// <summary>
/// Rejects JSON requests with invalid data before the action runs. Page requests are left to the action, which shows
/// the form again.
/// </summary>
public sealed class ValidationFilter : IActionFilter
{
    /// <inheritdoc />
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ModelState.IsValid || !context.HttpContext.Request.ExpectsJson())
        {
            return;
        }

        // An unreadable body is reported under an empty key or a JSON path; it belongs to no field on the form.
        var details = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 } && entry.Key.Length > 0 && !entry.Key.StartsWith('$'))
            .ToDictionary(
                entry => ToCamelCase(entry.Key),
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        var error = new ApiErrorDto
        {
            Code = ErrorCodes.BadRequest,
            Message = details.Count > 0 ? ErrorMessages.Validation : ErrorMessages.GetMessage(StatusCodes.Status400BadRequest),
            Details = details.Count > 0 ? details : null
        };

        context.Result = new BadRequestObjectResult(ApiResponseDto<object>.Fail(error, context.HttpContext.GetTraceId()));
    }


    /// <inheritdoc />
    public void OnActionExecuted(ActionExecutedContext context)
    {
    }


    private static string ToCamelCase(string key)
        => string.Join('.', key.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
