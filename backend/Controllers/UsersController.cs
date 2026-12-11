using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

/// <summary>
/// Эндпоинт списка исполнителей из api-contract.md (Issue 5.2).
/// </summary>
[ApiController]
[Authorize]
[Route("api/users")]
public class UsersController(IAssignmentService svc) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = UserRoles.Manager)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetExecutors(CancellationToken ct = default)
        => Ok(await svc.GetExecutorsAsync(ct));
}
