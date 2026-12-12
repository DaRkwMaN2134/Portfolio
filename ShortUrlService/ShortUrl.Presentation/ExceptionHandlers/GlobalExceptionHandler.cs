using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ShortUrl.Presentation.ExceptionHandlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "РЕАЛЬНАЯ ОШИБКА 500: {Message}", exception.Message);
            if (exception is FluentValidation.ValidationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                return true;
            }

            if (exception is OperationCanceledException || exception is TaskCanceledException)
            {
                httpContext.Response.StatusCode = 499; // 499 = Client Closed Request

                _logger.LogInformation("Запрос отменен клиентом: {Method} {Path}",
                    httpContext.Request.Method, httpContext.Request.Path);

                return true;
            }

            var (statusCode, problemDetails) = exception switch
            {
                KeyNotFoundException notFoundEx => (
                    StatusCodes.Status404NotFound,
                    new ProblemDetails
                    {
                        Status = StatusCodes.Status404NotFound,
                        Title = "Ресурс не найден",
                        Detail = notFoundEx.Message
                    }
                ),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Внутренняя ошибка сервера",
                        Detail = "Произошла непредвиденная ошибка. Попробуйте позже."
                    }
                )
            };

            _logger.LogError(exception, "Произошла ошибка: {Message}", exception.Message);
            httpContext.Response.StatusCode = problemDetails.Status.Value;
            await httpContext.Response.WriteAsJsonAsync(problemDetails);

            return true;
        }
    }
}
