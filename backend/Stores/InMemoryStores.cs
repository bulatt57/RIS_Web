using backend.Models;
using backend.Security;

namespace backend.Stores;

internal sealed class NoOpStoreTransaction : IStoreTransaction
{
    public Task CommitAsync(CancellationToken ct = default) => Task.CompletedTask;
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}

/// <summary>
/// InMemory-реализация IAssignmentStore для модульных тестов без PostgreSQL (Issue 4.1).
/// </summary>
public class InMemoryAssignmentStore : IAssignmentStore
{
    private readonly List<Department> _departments =
    [
        new Department { Id = 1, Code = "ACCESS", Name = "Сеть доступа" },
        new Department { Id = 2, Code = "TRANSPORT", Name = "Транспортная сеть" },
        new Department { Id = 3, Code = "MONITORING", Name = "Мониторинг" },
        new Department { Id = 4, Code = "OPERATIONS", Name = "Эксплуатация" }
    ];

    private readonly List<Assignment> _assignments = [];
    private int _nextId = 1;

    public Task<IStoreTransaction> BeginTransactionAsync(CancellationToken ct = default)
        => Task.FromResult<IStoreTransaction>(new NoOpStoreTransaction());

    public Task<Assignment?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_assignments.FirstOrDefault(a => a.Id == id));

    public Task<IReadOnlyList<Assignment>> GetAllAsync(AssignmentFilter filter, CancellationToken ct = default)
    {
        IEnumerable<Assignment> q = _assignments;
        if (!string.IsNullOrWhiteSpace(filter.Status))
            q = q.Where(a => a.Status == filter.Status);
        if (filter.DepartmentId is > 0)
            q = q.Where(a => a.DepartmentId == filter.DepartmentId.Value);
        if (filter.AssigneeUserId is > 0)
            q = q.Where(a => a.AssigneeUserId == filter.AssigneeUserId.Value);

        IReadOnlyList<Assignment> list = q
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .ToList();
        return Task.FromResult(list);
    }

    public async Task<int> CountAsync(AssignmentFilter filter, CancellationToken ct = default)
        => (await GetAllAsync(filter, ct)).Count;

    public Task AddAsync(Assignment assignment, CancellationToken ct = default)
    {
        if (assignment.Id == 0)
        {
            assignment.Id = _nextId++;
        }
        _assignments.Add(assignment);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => Task.CompletedTask;

    public Task<bool> DepartmentExistsAsync(int departmentId, CancellationToken ct = default)
        => Task.FromResult(_departments.Any(d => d.Id == departmentId));

    public Task<IReadOnlyList<Department>> GetAllDepartmentsAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Department>>(_departments.ToList());
}

/// <summary>
/// InMemory-реализация IUserStore для модульных тестов (Issue 4.1).
/// </summary>
public class InMemoryUserStore : IUserStore
{
    private readonly List<User> _users =
    [
        new User { Id = 1, FullName = "Салихов Рустам Ильдарович", Email = "r.salikhov@tattelecom.local", Role = UserRoles.Manager, PasswordHash = PasswordHasher.Hash("manager123") },
        new User { Id = 2, FullName = "Тухбатуллин Булат Айдарович", Email = "b.tukhbatullin@tattelecom.local", Role = UserRoles.Executor, PasswordHash = PasswordHasher.Hash("exec123") },
        new User { Id = 3, FullName = "Каримов Айрат Маратович", Email = "a.karimov@tattelecom.local", Role = UserRoles.Executor, PasswordHash = PasswordHasher.Hash("exec123") },
        new User { Id = 4, FullName = "Зарипова Алия Фаритовна", Email = "a.zaripova@tattelecom.local", Role = UserRoles.Viewer, PasswordHash = PasswordHasher.Hash("viewer123") },
        new User { Id = 5, FullName = "Ибрагимов Тимур Рафаэлевич", Email = "t.ibragimov@tattelecom.local", Role = UserRoles.Executor, PasswordHash = PasswordHasher.Hash("exec123") }
    ];

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<User?> GetDefaultByRoleAsync(string role, CancellationToken ct = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Role == role));

    public Task<IReadOnlyList<User>> GetExecutorsAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<User>>(_users.Where(u => u.Role == UserRoles.Executor).ToList());
}
