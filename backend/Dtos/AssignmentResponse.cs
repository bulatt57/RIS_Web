namespace backend.Dtos;

public class StatusLogItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public DateTimeOffset ChangedAt { get; set; }
}

/// <summary>
/// Выходной DTO поручения, включающий все поля ТЗ (urgent, deadline, startedAt, closedAt, statusLogs).
/// </summary>
public class AssignmentResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int SiteId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public bool Urgent { get; set; }
    public DateTimeOffset Deadline { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public bool IsOverdue { get; set; }
    public IReadOnlyList<StatusLogItemDto> StatusLogs { get; set; } = Array.Empty<StatusLogItemDto>();
}
