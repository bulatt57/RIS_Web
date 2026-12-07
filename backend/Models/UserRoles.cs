namespace backend.Models;

/// <summary>
/// Константы ролей пользователей согласно ТЗ (manager — руководитель, executor — исполнитель, viewer — наблюдатель).
/// </summary>
public static class UserRoles
{
    public const string Manager = "manager";
    public const string Executor = "executor";
    public const string Viewer = "viewer";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Manager,
        Executor,
        Viewer
    };
}
