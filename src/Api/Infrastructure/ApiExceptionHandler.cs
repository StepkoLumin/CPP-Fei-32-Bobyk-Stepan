using Core;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Infrastructure;

public sealed class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int Status, string Title, string? Detail) r = exception switch
        {
            BadHttpRequestException bad => (bad.StatusCode, "Некоректний запит.", null),
            DomainException domain => (StatusCodes.Status409Conflict, "Порушено бізнес-правило.", domain.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "Некоректні дані.", null),
            _ => (StatusCodes.Status500InternalServerError, "Внутрішня помилка сервера.", null)
        };

        httpContext.Response.StatusCode = r.Status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = r.Status, Title = r.Title, Detail = r.Detail }
        });
    }
}