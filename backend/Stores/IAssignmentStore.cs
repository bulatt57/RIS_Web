using backend.Models;

namespace backend.Stores;

public interface IStoreTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct = default);
}

public class AssignmentFilter
{
    public string? Status { get; set; }
    public int? DepartmentId { get; set; }
    public int? AssigneeUserId { get; set; }
}

/// <summary>
/// Тонкий интерфейс хранилища поручений (Issue 4.1).
/// Позволяет переключать реализацию EfAssignmentStore ↔ InMemoryAssignmentStore без изменения AssignmentService.
/// </summary>
public interface IAssignmentStore
{
    Task<IStoreTransaction> BeginTransactionAsync(CancellationToken ct = default);
    Task<Assignment?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Assignment>> GetAllAsync(AssignmentFilter filter, CancellationToken ct = default);
    Task<int> CountAsync(AssignmentFilter filter, CancellationToken ct = default);
    Task AddAsync(Assignment assignment, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<bool> DepartmentExistsAsync(int departmentId, CancellationToken ct = default);
    Task<IReadOnlyList<Department>> GetAllDepartmentsAsync(CancellationToken ct = default);
}
