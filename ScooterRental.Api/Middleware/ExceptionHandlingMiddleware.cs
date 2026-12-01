using Microsoft.AspNetCore.Mvc;
using ScooterRental.Api.Exceptions;

namespace ScooterRental.Api.Middleware
{
    public class ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                var (status, title) = ex switch
                {
                    ArgumentException => (StatusCodes.Status400BadRequest, "Некоректні дані"),
                    UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Помилка автентифікації"),
                    ForbiddenException => (StatusCodes.Status403Forbidden, "Доступ заборонено"),
                    NotFoundException => (StatusCodes.Status404NotFound, "Ресурс не знайдено"),
                    BusinessRuleException => (StatusCodes.Status409Conflict, "Порушено бізнес-правило"),
                    _ => (StatusCodes.Status500InternalServerError, "Внутрішня помилка сервера")
                };

                if (status == StatusCodes.Status500InternalServerError)
                    logger.LogError(ex, "Необроблений виняток");

                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = status == StatusCodes.Status500InternalServerError
                        ? "Спробуйте повторити запит пізніше."
                        : ex.Message
                });
            }
        }
    }
}
