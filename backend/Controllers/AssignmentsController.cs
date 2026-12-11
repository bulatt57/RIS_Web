using System.Security.Claims;
using backend.Dtos;
using backend.Models;
using backend.Services;
using backend.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/assignments")]
[Route("api/tickets")]
public class AssignmentsController(IAssignmentService assignmentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssignmentResponse>>> GetAll(
        [FromQuery] string? status = null,
        [FromQuery] int? departmentId = null,
        [FromQuery] int? assigneeUserId = null,
        CancellationToken ct = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
        {
            return Unauthorized();
        }

        var filter = new AssignmentFilter
        {
            Status = status,
            DepartmentId = departmentId,
            AssigneeUserId = assigneeUserId
        };
        return Ok(await assignmentService.GetAllAsync(filter, userId, role, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssignmentResponse>> GetById(int id, CancellationToken ct = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
        {
            return Unauthorized();
        }

        var result = await assignmentService.GetByIdAsync(id, userId, role, ct);
        return result.IsSuccess ? Ok(result.Data) : ToErrorResult(result);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Manager)]
    public async Task<ActionResult<AssignmentResponse>> Create(
        [FromBody] CreateAssignmentRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetCurrentUser(out var userId, out _))
        {
            return Unauthorized();
        }

        var result = await assignmentService.CreateAsync(request, userId, ct);
        if (!result.IsSuccess)
        {
            return ToErrorResult(result);
        }

        var created = result.Data!;
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = UserRoles.Manager)]
    public async Task<ActionResult<AssignmentResponse>> AssignAssignee(
        int id,
        [FromBody] AssignAssigneeRequest request,
        CancellationToken ct = default)
    {
        var result = await assignmentService.AssignUserAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Data) : ToErrorResult(result);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<AssignmentResponse>> ChangeStatus(
        int id,
        [FromBody] ChangeStatusRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetCurrentUser(out var userId, out var role))
        {
            return Unauthorized();
        }

        var result = await assignmentService.ChangeStatusAsync(id, request, userId, role, ct);
        return result.IsSuccess ? Ok(result.Data) : ToErrorResult(result);
    }

    private bool TryGetCurrentUser(out int userId, out string role)
    {
        userId = 0;
        role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out userId) && !string.IsNullOrEmpty(role);
    }

    private ActionResult<AssignmentResponse> ToErrorResult(ServiceResult<AssignmentResponse> result)
    {
        return result.ErrorType switch
        {
            OperationErrorType.Validation => ValidationProblem(new ValidationProblemDetails(
                result.ValidationErrors ?? new Dictionary<string, string[]>())
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Ошибка проверки полей",
                Detail = result.ErrorMessage
            }),
            OperationErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Доступ запрещён",
                Detail = result.ErrorMessage
            }),
            OperationErrorType.NotFound => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Запись не найдена",
                Detail = result.ErrorMessage
            }),
            OperationErrorType.Conflict => Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Конфликт состояния процесса",
                Detail = result.ErrorMessage
            }),
            _ => Problem(
                title: "Сервер не смог обработать запрос",
                detail: result.ErrorMessage,
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
