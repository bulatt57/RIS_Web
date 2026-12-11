using System.Security.Claims;
using System.Text.Encodings.Web;
using backend.Models;
using backend.Stores;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace backend.Security;

public class BearerTokenAuthOptions : AuthenticationSchemeOptions
{
    public const string DefaultScheme = "TaskControlBearer";
}

/// <summary>
/// Обработчик аутентификации (Issue 1.4, 3.2, 5.2).
/// Поддерживает Bearer-токен из POST /api/auth/login, а также учебные dev-токены
/// (dev-manager, dev-executor, dev-viewer) для удобной проверки в Swagger/curl.
/// </summary>
public class BearerTokenAuthHandler(
    IOptionsMonitor<BearerTokenAuthOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ITokenService tokenService,
    IUserStore userStore)
    : AuthenticationHandler<BearerTokenAuthOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? rawToken = null;

        if (Request.Headers.TryGetValue("Authorization", out var authHeaders))
        {
            var header = authHeaders.FirstOrDefault()?.Trim();
            if (!string.IsNullOrEmpty(header) &&
                header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                rawToken = header["Bearer ".Length..].Trim();
            }
        }
        else if (Request.Headers.TryGetValue("X-Api-Key", out var apiKeyHeaders))
        {
            rawToken = apiKeyHeaders.FirstOrDefault()?.Trim();
        }

        if (string.IsNullOrEmpty(rawToken))
        {
            return AuthenticateResult.NoResult();
        }

        // 1. Проверка подписанного HMAC-токена от POST /api/auth/login
        var principal = tokenService.ValidateToken(rawToken, Scheme.Name);
        if (principal is not null)
        {
            return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
        }

        // 2. Учебные dev-токены для Swagger/curl-проверок (dev-manager / dev-executor / dev-viewer)
        var devRole = rawToken switch
        {
            "dev-manager" => UserRoles.Manager,
            "dev-executor" => UserRoles.Executor,
            "dev-viewer" => UserRoles.Viewer,
            _ => null
        };

        if (devRole is not null)
        {
            var user = await userStore.GetDefaultByRoleAsync(devRole, Context.RequestAborted);
            if (user is not null)
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Role, user.Role)
                };
                var devPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
                return AuthenticateResult.Success(new AuthenticationTicket(devPrincipal, Scheme.Name));
            }
        }

        return AuthenticateResult.Fail("Недействительный или просроченный токен авторизации.");
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.ContentType = "application/problem+json";

        await Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Требуется аутентификация",
            Detail = "Передайте заголовок Authorization: Bearer <token> (получите токен через POST /api/auth/login или используйте dev-manager)."
        });
    }

    protected override async Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        Response.ContentType = "application/problem+json";

        await Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Доступ запрещён",
            Detail = "Недостаточно прав для выполнения операции (требуется роль Manager)."
        });
    }
}
