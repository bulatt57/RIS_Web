namespace backend.Models;

/// <summary>
/// Главный объект — Поручение (таблица assignments в PostgreSQL).
/// </summary>
public class Assignment
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string Status { get; set; } = "New";
    public bool Urgent { get; set; }
    public DateTimeOffset Deadline { get; set; } = DateTimeOffset.UtcNow.AddDays(2);
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public Department? Department { get; set; }
    public User? CreatedByUser { get; set; }
    public User? AssigneeUser { get; set; }
    public ICollection<StatusLog> StatusLogs { get; set; } = new List<StatusLog>();
}
