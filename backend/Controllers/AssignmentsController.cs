using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/assignments")]
[Route("api/tickets")]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public AssignmentsController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<AssignmentResponse>> GetAll()
    {
        return Ok(_assignmentService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<AssignmentResponse> GetById(int id)
    {
        var item = _assignmentService.GetById(id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Запись не найдена",
                Detail = $"Поручение с id={id} не существует."
            });
        }

        return Ok(item);
    }

    [HttpPost]
    public ActionResult<AssignmentResponse> Create([FromBody] CreateAssignmentRequest request)
    {
        var currentUserId = ResolveCurrentUserId();
        var result = _assignmentService.Create(request, currentUserId);
        if (!result.IsSuccess)
        {
            return ToErrorActionResult(result);
        }

        var created = result.Data!;
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/assignee")]
    public ActionResult<AssignmentResponse> AssignAssignee(int id, [FromBody] AssignAssigneeRequest request)
    {
        var currentUserId = ResolveCurrentUserId();
        var result = _assignmentService.AssignUser(id, request, currentUserId);
        return ToActionResult(result);
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<AssignmentResponse> ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        var currentUserId = ResolveCurrentUserId();
        var result = _assignmentService.ChangeStatus(id, request, currentUserId);
        return ToActionResult(result);
    }

    private int? ResolveCurrentUserId()
    {
        if (Request.Headers.TryGetValue("X-User-Id", out var headerVal) &&
            int.TryParse(headerVal.FirstOrDefault(), out var userId) &&
            userId > 0)
        {
            return userId;
        }

        return null;
    }

    private ActionResult<AssignmentResponse> ToActionResult(ServiceResult<AssignmentResponse> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        return ToErrorActionResult(result);
    }

    private ActionResult<AssignmentResponse> ToErrorActionResult(ServiceResult<AssignmentResponse> result)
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
