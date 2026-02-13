using System.Net;
using System.Text.Json;
using Kursello.Common.Exceptions;
using Kursello.Common.Models;

namespace Kursello.API.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionHandlerMiddleware(
            RequestDelegate next, 
            ILogger<ExceptionHandlerMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var apiResponse = new ApiResponse<object>
            {
                Success = false,
                Error = exception.Message
            };

            // Проверяем конкретные типы исключений сначала
            switch (exception)
            {
                case NotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    _logger.LogWarning(exception, "Resource not found");
                    break;

                case UnauthorizedException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    _logger.LogWarning(exception, "Unauthorized access");
                    break;

                case ForbiddenException:
                    response.StatusCode = (int)HttpStatusCode.Forbidden;
                    _logger.LogWarning(exception, "Forbidden access");
                    break;

                case ValidationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    _logger.LogWarning(exception, "Validation error");
                    break;

                case ConflictException:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    _logger.LogWarning(exception, "Conflict error");
                    break;

                case AppException appException:
                    // Общий AppException проверяем после всех конкретных типов
                    response.StatusCode = appException.StatusCode;
                    apiResponse.Error = appException.Message;
                    _logger.LogWarning(exception, "Application exception occurred");
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    apiResponse.Error = _environment.IsDevelopment() 
                        ? $"{exception.Message} - {exception.StackTrace}" 
                        : "An internal server error occurred";
                    _logger.LogError(exception, "Unhandled exception occurred");
                    break;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = _environment.IsDevelopment()
            };

            var json = JsonSerializer.Serialize(apiResponse, options);
            await response.WriteAsync(json);
        }
    }
}