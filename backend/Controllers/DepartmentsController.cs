using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

/// <summary>
/// Эндпоинт справочника подразделений из api-contract.md (Issue 5.2).
/// </summary>
[ApiController]
[Authorize]
[Route("api/departments")]
public class DepartmentsController(IAssignmentService svc) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentResponse>>> GetAll(CancellationToken ct = default)
        => Ok(await svc.GetAllDepartmentsAsync(ct));
}
