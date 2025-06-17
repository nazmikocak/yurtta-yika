using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Logs;

namespace YurttaYika.Web.Utilities
{
    /// <summary>
    /// Turns the validation errors of a request into the common error response.
    /// </summary>
    public static class ModelStateConverter
    {
        public static IActionResult ToValidationResponse(this ActionContext context, string validationErrorCode)
        {
            var details = context.ToErrorDetails();
            var error = new ApiErrorDto
            {
                Code = validationErrorCode,
                Message = "Lütfen işaretli alanları kontrol edin.",
                Details = details
            };

            context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                .CreateLogger(typeof(ModelStateConverter))
                .RequestValidationFailed(validationErrorCode, details.Keys);

            return new BadRequestObjectResult(ApiResponseDto<object>.Fail(error, context.HttpContext.GetTraceId()));
        }


        private static Dictionary<string, string[]> ToErrorDetails(this ActionContext context)
        {
            // A value of the wrong type is reported under a JSON path with an English text of the JSON reader.
            return context.ModelState
                .Where(entry => entry.Value is { Errors.Count: > 0 })
                .ToDictionary(
                    entry => ToFieldName(entry.Key),
                    entry => entry.Key.StartsWith('$')
                        ? ["Geçerli bir değer girin."]
                        : entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());
        }


        private static string ToFieldName(string key)
        {
            var path = key.StartsWith("$.") ? key[2..] : key;

            return string.Join('.', path.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
        }
    }
}
