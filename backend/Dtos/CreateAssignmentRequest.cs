using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

/// <summary>
/// Входной DTO для создания поручения (Issue 1.3, 1.4, 5.3).
/// Клиент не передаёт id, number, status, assigneeUserId и createdByUserId.
/// </summary>
public class CreateAssignmentRequest
{
    [Required(ErrorMessage = "Поле title обязательно.")]
    [StringLength(80, MinimumLength = 5, ErrorMessage = "Поле title должно содержать от 5 до 80 символов.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Поле title не может состоять только из пробелов.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле departmentId обязательно.")]
    [Range(1, int.MaxValue, ErrorMessage = "Поле departmentId должно быть целым числом больше нуля.")]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Поле description обязательно.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Поле description должно содержать от 10 до 500 символов.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Поле description не может состоять только из пробелов.")]
    public string Description { get; set; } = string.Empty;

    public DateTimeOffset? DueDate { get; set; }
}
