using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
public class SystemController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;
    private readonly IHostEnvironment _environment;

    public SystemController(IAssignmentService assignmentService, IHostEnvironment environment)
    {
        _assignmentService = assignmentService;
        _environment = environment;
    }

    /// <summary>
    /// Публичная проверка живости процесса (ЛР7: возвращает 200 OK без тела заявки).
    /// </summary>
    [AllowAnonymous]
    [HttpGet("/health")]
    public IActionResult GetHealth()
    {
        return Ok("Healthy");
    }

    /// <summary>
    /// Защищённые сведения о приложении и среде (Issue #14 / 3.2: требует авторизации).
    /// </summary>
    [Authorize]
    [HttpGet("/info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            app = _assignmentService.GetApplicationName(),
            environment = _environment.EnvironmentName,
            version = "ЛР10",
            note = _assignmentService.GetLabStageNote()
        });
    }
}
