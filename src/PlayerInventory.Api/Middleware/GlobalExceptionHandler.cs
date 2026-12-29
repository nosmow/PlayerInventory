using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.Api.Middleware;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        (int Status, string Code)? error = exception switch
        {
            InvalidCredentialsException ex => (StatusCodes.Status401Unauthorized, ex.Code),
            NotFoundException ex => (StatusCodes.Status404NotFound, ex.Code),
            ConflictException ex => (StatusCodes.Status409Conflict, ex.Code),
            DomainException ex => (ToStatusCode(ex.ErrorType), ex.Code),
            _ => null
        };

        if (error is null)
            return false;

        httpContext.Response.StatusCode = error.Value.Status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = error.Value.Status,
                Detail = exception.Message,
                Extensions = { ["code"] = error.Value.Code }
            }
        });
    }

    private static int ToStatusCode(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError
    };
}