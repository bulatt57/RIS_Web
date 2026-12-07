namespace backend.Dtos;

/// <summary>
/// DTO элемента справочника подразделений (GET /api/departments).
/// </summary>
public class DepartmentResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// DTO пользователя системы (GET /api/users).
/// </summary>
public class UserResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
}
