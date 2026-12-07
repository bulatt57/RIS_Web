using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace backend.Security;

/// <summary>
/// Единый централизованный обработчик неожиданных исключений (Issue #16 / 4.2).
/// Исключает дублирование try/catch между контроллерами и middleware.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            "Request failed; method={Method}; path={Path}; error={ErrorType}",
            httpContext.Request.Method,
            httpContext.Request.Path.Value,
            exception.GetType().Name);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Сервер не смог обработать запрос",
            Detail = "Произошла внутренняя ошибка на сервере. Повторите попытку позже."
        };

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
