using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Stores;

internal sealed class NoOpStoreTransaction : IStoreTransaction
{
    public Task CommitAsync(CancellationToken ct = default) => Task.CompletedTask;
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}

/// <summary>
/// InMemory-реализация IAssignmentStore для модульных тестов без PostgreSQL.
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
/// InMemory-реализация IUserStore для модульных тестов.
/// </summary>
public class InMemoryUserStore : IUserStore
{
    private readonly List<User> _users;

    public InMemoryUserStore()
    {
        var hasher = new PasswordHasher<User>();
        _users =
        [
            CreateUser(hasher, 1, "Салихов Рустам Ильдарович", "r.salikhov@tattelecom.local", UserRoles.Manager, "Manager123!"),
            CreateUser(hasher, 2, "Тухбатуллин Булат Айдарович", "b.tukhbatullin@tattelecom.local", UserRoles.Executor, "Executor123!"),
            CreateUser(hasher, 3, "Каримов Айрат Маратович", "a.karimov@tattelecom.local", UserRoles.Executor, "Executor123!"),
            CreateUser(hasher, 4, "Зарипова Алия Фаритовна", "a.zaripova@tattelecom.local", UserRoles.Viewer, "Viewer123!"),
            CreateUser(hasher, 5, "Ибрагимов Тимур Рафаэлевич", "t.ibragimov@tattelecom.local", UserRoles.Executor, "Executor123!")
        ];
    }

    private static User CreateUser(IPasswordHasher<User> hasher, int id, string name, string email, string role, string pwd)
    {
        var u = new User { Id = id, FullName = name, Email = email, Role = role };
        u.PasswordHash = hasher.HashPassword(u, pwd);
        return u;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<User?> GetDefaultByRoleAsync(string role, CancellationToken ct = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Role == role));

    public Task<IReadOnlyList<User>> GetExecutorsAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<User>>(_users.Where(u => u.Role == UserRoles.Executor).ToList());
}
