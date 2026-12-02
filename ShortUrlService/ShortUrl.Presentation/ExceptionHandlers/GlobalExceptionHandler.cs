using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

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
            if (exception is FluentValidation.ValidationException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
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
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
