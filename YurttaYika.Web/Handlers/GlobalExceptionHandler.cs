using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Diagnostics;
using YurttaYika.Entity.DTOs.Responses;
using YurttaYika.Entity.Logs;
using YurttaYika.Service.Exceptions;
using YurttaYika.Service.Exceptions.Types;
using YurttaYika.Web.Utilities;

namespace YurttaYika.Web.Handlers
{
    /// <summary>
    /// Turns exceptions into a JSON error or, for page requests, into a status code that opens the error page.
    /// </summary>
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IHostEnvironment _environment;
        private readonly ILogger<GlobalExceptionHandler> _logger;


        public GlobalExceptionHandler(IHostEnvironment environment, ILogger<GlobalExceptionHandler> logger)
        {
            _environment = environment;
            _logger = logger;
        }


        /// <inheritdoc />
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode;
            ApiErrorDto error;

            switch (exception)
            {
                case NotFoundException ex:
                    statusCode = StatusCodes.Status404NotFound;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case BadRequestException ex:
                    statusCode = StatusCodes.Status400BadRequest;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case UnauthorizedException ex:
                    statusCode = StatusCodes.Status401Unauthorized;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case ForbiddenException ex:
                    statusCode = StatusCodes.Status403Forbidden;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case ConflictException ex:
                    statusCode = StatusCodes.Status409Conflict;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case TooManyRequestsException ex:
                    statusCode = StatusCodes.Status429TooManyRequests;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case BadGatewayException ex:
                    statusCode = StatusCodes.Status502BadGateway;
                    error = new ApiErrorDto { Code = ex.Code, Message = ex.Message };
                    break;

                case BadHttpRequestException ex:
                    statusCode = ex.StatusCode;
                    error = new ApiErrorDto { Code = $"{ErrorCodes.Prefix}-{statusCode}", Message = "Lütfen sayfayı yenileyip yeniden deneyin." };
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    error = new ApiErrorDto
                    {
                        Code = ErrorCodes.Unexpected,
                        Message = "Beklenmeyen bir sorun oluştu. Lütfen biraz sonra yeniden deneyin.",
                        Debug = _environment.IsDevelopment() ? exception.ToString() : null
                    };
                    break;
            }

            // The message shown on screen is not logged, because some carry an e-mail address.
            switch (statusCode)
            {
                case StatusCodes.Status500InternalServerError:
                    _logger.RequestCrashed(exception, error.Code);
                    break;

                // A mail server's answer may repeat the recipient's address, so only its type and code are written.
                case StatusCodes.Status502BadGateway when error.Code.Equals(ErrorCodes.EmailNotSent):
                    _logger.MailRequestFailed(error.Code, exception.InnerException?.GetType().Name,
                        (int?)(exception.InnerException as SmtpCommandException)?.StatusCode);
                    break;

                case StatusCodes.Status502BadGateway:
                    _logger.RequestFailed(exception.InnerException, error.Code);
                    break;

                case StatusCodes.Status429TooManyRequests:
                    _logger.RequestThrottled(error.Code);
                    break;

                default:
                    _logger.RequestRejected(error.Code);
                    break;
            }

            context.Response.StatusCode = statusCode;

            if (context.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                await context.Response.WriteAsJsonAsync(ApiResponseDto<object>.Fail(error, context.GetTraceId()), cancellationToken);
                return true;
            }

            // The body stays empty, so the status code page middleware opens the error page; it reads the error from here.
            context.Items[typeof(ApiErrorDto)] = error;
            return true;
        }
    }
}
