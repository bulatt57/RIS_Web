using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

/// <summary>
/// Входной DTO для смены статуса (Issue 1.3: добавлено поле CancelReason).
/// </summary>
public class ChangeStatusRequest
{
    [Required(ErrorMessage = "Поле status обязательно.")]
    [RegularExpression("^(New|InProgress|Closed|Cancelled)$",
        ErrorMessage = "Допустимые статусы: New, InProgress, Closed, Cancelled.")]
    public string Status { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Причина отмены не должна превышать 500 символов.")]
    public string? CancelReason { get; set; }
}
