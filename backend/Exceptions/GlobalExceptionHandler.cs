using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace backend.Exceptions;

/// <summary>
/// Единый глобальный обработчик исключений (Issue 4.2).
/// В Production скрывает детали исключения; в Development добавляет ex.Message без stack trace.
/// </summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        logger.LogError(ex, "Unhandled exception on {Path}", ctx.Request.Path);

        var pd = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Сервер не смог обработать запрос",
            Detail = env.IsDevelopment() ? ex.Message : "Повторите попытку позже.",
            Instance = ctx.Request.Path
        };

        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsJsonAsync(pd, ct);
        return true;
    }
}
