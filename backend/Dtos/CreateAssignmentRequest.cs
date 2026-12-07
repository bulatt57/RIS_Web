using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

/// <summary>
/// Входной DTO для создания поручения со строгой валидацией моделей (Issue #20 / 5.3).
/// Клиент передаёт только изменяемые человеком поля.
/// </summary>
public class CreateAssignmentRequest : IValidatableObject
{
    [Required(ErrorMessage = "Поле title обязательно для заполнения.")]
    [StringLength(80, MinimumLength = 5, ErrorMessage = "Поле title должно содержать от 5 до 80 символов.")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Поле departmentId должно быть целым числом больше нуля.")]
    public int? DepartmentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Поле siteId должно быть целым числом больше нуля.")]
    public int? SiteId { get; set; }

    [Required(ErrorMessage = "Поле description обязательно для заполнения.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Поле description должно содержать от 10 до 500 символов.")]
    public string Description { get; set; } = string.Empty;

    public bool Urgent { get; set; }

    public DateTimeOffset? Deadline { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Поле createdByUserId должно быть целым числом больше нуля.")]
    public int? CreatedByUserId { get; set; }

    public int ResolvedDepartmentId => DepartmentId ?? SiteId ?? 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var trimmedTitle = Title?.Trim() ?? string.Empty;
        if (trimmedTitle.Length < 5 || trimmedTitle.Length > 80)
        {
            yield return new ValidationResult(
                "Поле title без учёта крайних пробелов должно содержать от 5 до 80 символов.",
                new[] { nameof(Title) });
        }

        var trimmedDescription = Description?.Trim() ?? string.Empty;
        if (trimmedDescription.Length < 10 || trimmedDescription.Length > 500)
        {
            yield return new ValidationResult(
                "Поле description без учёта крайних пробелов должно содержать от 10 до 500 символов.",
                new[] { nameof(Description) });
        }

        if (ResolvedDepartmentId <= 0)
        {
            yield return new ValidationResult(
                "Необходимо указать положительный идентификатор подразделения (departmentId или siteId).",
                new[] { nameof(DepartmentId) });
        }
    }
}
