using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

/// <summary>
/// Контроллер справочника подразделений ЕЦУиМС (Issue #19 / 5.2: сверка API-контракта и реализации).
/// </summary>
[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public DepartmentsController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<DepartmentResponse>> GetAll()
    {
        return Ok(_assignmentService.GetDepartments());
    }

    [HttpGet("{id:int}")]
    public ActionResult<DepartmentResponse> GetById(int id)
    {
        var item = _assignmentService.GetDepartmentById(id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Подразделение не найдено",
                Detail = $"Подразделение с id={id} не существует."
            });
        }

        return Ok(item);
    }
}

/// <summary>
/// Контроллер справочника пользователей и исполнителей (Issue #19 / 5.2).
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public UsersController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<UserResponse>> GetAll(
        [FromQuery] string? role = null,
        [FromQuery] int? departmentId = null)
    {
        return Ok(_assignmentService.GetUsers(role, departmentId));
    }

    [HttpGet("{id:int}")]
    public ActionResult<UserResponse> GetById(int id)
    {
        var item = _assignmentService.GetUserById(id);
        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Пользователь не найден",
                Detail = $"Пользователь с id={id} не существует."
            });
        }

        return Ok(item);
    }
}
