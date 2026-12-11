namespace backend.Models;

/// <summary>
/// Единый источник правды для ролей пользователей согласно ТЗ (Issue 1.2).
/// </summary>
public static class UserRoles
{
    public const string Manager = "Manager";
    public const string Executor = "Executor";
    public const string Viewer = "Viewer";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Manager,
        Executor,
        Viewer
    };
}
