using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Stores;

internal sealed class EfStoreTransaction(IDbContextTransaction inner) : IStoreTransaction
{
    public Task CommitAsync(CancellationToken ct = default) => inner.CommitAsync(ct);
    public ValueTask DisposeAsync() => inner.DisposeAsync();
}

public class EfAssignmentStore(AppDbContext db) : IAssignmentStore
{
    public async Task<IStoreTransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        var tx = await db.Database.BeginTransactionAsync(ct);
        return new EfStoreTransaction(tx);
    }

    public Task<Assignment?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return db.Assignments.FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<IReadOnlyList<Assignment>> GetAllAsync(AssignmentFilter filter, CancellationToken ct = default)
    {
        var query = ApplyFilter(db.Assignments.AsNoTracking(), filter);
        return await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(AssignmentFilter filter, CancellationToken ct = default)
    {
        return ApplyFilter(db.Assignments.AsNoTracking(), filter).CountAsync(ct);
    }

    public async Task AddAsync(Assignment assignment, CancellationToken ct = default)
    {
        await db.Assignments.AddAsync(assignment, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
    {
        return db.SaveChangesAsync(ct);
    }

    public Task<bool> DepartmentExistsAsync(int departmentId, CancellationToken ct = default)
    {
        return db.Departments.AnyAsync(d => d.Id == departmentId, ct);
    }

    public async Task<IReadOnlyList<Department>> GetAllDepartmentsAsync(CancellationToken ct = default)
    {
        return await db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync(ct);
    }

    private static IQueryable<Assignment> ApplyFilter(IQueryable<Assignment> query, AssignmentFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            query = query.Where(a => a.Status == filter.Status);
        }

        if (filter.DepartmentId is > 0)
        {
            query = query.Where(a => a.DepartmentId == filter.DepartmentId.Value);
        }

        if (filter.AssigneeUserId is > 0)
        {
            query = query.Where(a => a.AssigneeUserId == filter.AssigneeUserId.Value);
        }

        return query;
    }
}
