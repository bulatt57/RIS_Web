using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

/// <summary>
/// Входной DTO для отдельного назначения исполнителя: PATCH /api/assignments/{id}/assignee
/// </summary>
public class AssignAssigneeRequest
{
    [Required(ErrorMessage = "Поле assigneeUserId обязательно.")]
    [Range(1, int.MaxValue, ErrorMessage = "Поле assigneeUserId должно быть целым числом больше нуля.")]
    public int AssigneeUserId { get; set; }
}
