using backend.Models;

namespace backend.Stores;

/// <summary>
/// Интерфейс хранилища пользователей (Issue 4.1, 5.2).
/// </summary>
public interface IUserStore
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetDefaultByRoleAsync(string role, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetExecutorsAsync(CancellationToken ct = default);
}
