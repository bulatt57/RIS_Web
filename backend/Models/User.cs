namespace backend.Models;

/// <summary>
/// Пользователь системы: руководитель, исполнитель или наблюдатель (таблица users в PostgreSQL).
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = UserRoles.Executor;
    public int? DepartmentId { get; set; }

    public Department? Department { get; set; }
    public ICollection<Assignment> CreatedAssignments { get; set; } = new List<Assignment>();
    public ICollection<Assignment> AssignedAssignments { get; set; } = new List<Assignment>();
    public ICollection<StatusLog> StatusChanges { get; set; } = new List<StatusLog>();
}
