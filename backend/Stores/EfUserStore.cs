using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Stores;

public class EfUserStore(AppDbContext db) : IUserStore
{
    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, ct);
    }

    public Task<User?> GetDefaultByRoleAsync(string role, CancellationToken ct = default)
    {
        return db.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync(u => u.Role == role, ct);
    }

    public async Task<IReadOnlyList<User>> GetExecutorsAsync(CancellationToken ct = default)
    {
        return await db.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRoles.Executor)
            .OrderBy(u => u.Id)
            .ToListAsync(ct);
    }
}
