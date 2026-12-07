namespace backend.Models;

/// <summary>
/// Журнал смены статусов поручения (таблица status_log в PostgreSQL).
/// </summary>
public class StatusLog
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int UserId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = "New";
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;

    public Assignment? Assignment { get; set; }
    public User? User { get; set; }
}
