namespace backend.Models;

/// <summary>
/// Пользователь системы: руководитель (Manager), исполнитель (Executor) или наблюдатель (Viewer).
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = UserRoles.Executor;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Assignment> CreatedAssignments { get; set; } = new List<Assignment>();
    public ICollection<Assignment> AssignedAssignments { get; set; } = new List<Assignment>();
}
