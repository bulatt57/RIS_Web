using System.Security.Claims;
using backend.Auth;
using backend.Dtos;
using backend.Models;
using backend.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IUserStore userStore,
    IPasswordHasher<User> passwordHasher,
    IJwtTokenService tokenService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct = default)
    {
        var user = await userStore.GetByEmailAsync(request.Email, ct);
        if (user is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Ошибка входа",
                Detail = "Неверный email или пароль."
            });
        }

        PasswordVerificationResult verify;
        try
        {
            verify = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        }
        catch (FormatException)
        {
            verify = PasswordVerificationResult.Failed;
        }
        if (verify == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Ошибка входа",
                Detail = "Неверный email или пароль."
            });
        }

        var token = tokenService.IssueToken(user);
        return Ok(new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            User = new UserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            }
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> Me(CancellationToken ct = default)
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var userId))
        {
            return Unauthorized();
        }

        var user = await userStore.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        });
    }
}
