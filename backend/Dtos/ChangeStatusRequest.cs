using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

/// <summary>
/// Входной DTO для отдельной смены статуса: PATCH /api/assignments/{id}/status
/// </summary>
public class ChangeStatusRequest
{
    [Required(ErrorMessage = "Поле status обязательно.")]
    [RegularExpression("^(New|InProgress|Closed|Cancelled)$",
        ErrorMessage = "Недопустимый статус. Разрешены: New, InProgress, Closed, Cancelled.")]
    public string Status { get; set; } = string.Empty;
}
