using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
public class SystemController(IAssignmentService assignmentService, IHostEnvironment environment) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("/health")]
    public IActionResult GetHealth() => Ok("Healthy");

    // Issue 3.2: GET /info защищён авторизацией роли Manager
    [Authorize(Roles = UserRoles.Manager)]
    [HttpGet("/info")]
    public IActionResult GetInfo() => Ok(new
    {
        app = assignmentService.GetApplicationName(),
        environment = environment.EnvironmentName,
        version = "ЛР10",
        note = assignmentService.GetLabStageNote()
    });
}
