using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories;

public class EfAssignmentRepository : IAssignmentRepository
{
    private readonly AppDbContext _db;

    public EfAssignmentRepository(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Assignment> GetAllOrderedByCreatedDesc()
    {
        return _db.Assignments
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .ToList();
    }

    public Assignment? GetById(int id)
    {
        return _db.Assignments.FirstOrDefault(a => a.Id == id);
    }

    public Assignment? GetByIdWithLogs(int id)
    {
        return _db.Assignments
            .AsNoTracking()
            .Include(a => a.StatusLogs.OrderBy(l => l.ChangedAt))
            .FirstOrDefault(a => a.Id == id);
    }

    public bool DepartmentExists(int departmentId)
    {
        return _db.Departments.Any(d => d.Id == departmentId);
    }

    public User? GetUserById(int userId)
    {
        return _db.Users.AsNoTracking().FirstOrDefault(u => u.Id == userId);
    }

    public User? GetDefaultManager()
    {
        return _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .FirstOrDefault(u => u.Role == UserRoles.Manager);
    }

    public IReadOnlyList<Department> GetAllDepartments()
    {
        return _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToList();
    }

    public Department? GetDepartmentById(int id)
    {
        return _db.Departments
            .AsNoTracking()
            .FirstOrDefault(d => d.Id == id);
    }

    public IReadOnlyList<User> GetUsers(string? role = null, int? departmentId = null)
    {
        var query = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
        {
            var normalizedRole = role.Trim().ToLowerInvariant();
            query = query.Where(u => u.Role == normalizedRole);
        }

        if (departmentId is > 0)
        {
            query = query.Where(u => u.DepartmentId == departmentId.Value);
        }

        return query.OrderBy(u => u.Id).ToList();
    }

    /// <summary>
    /// Атомарное создание поручения, присвоение регистрационного номера ПОР-ГГГГ-NNNN
    /// и запись стартового события в status_log внутри единой транзакции БД (Issue #5 / 1.5).
    /// </summary>
    public Assignment CreateInTransaction(Assignment assignment, int actorUserId)
    {
        using var transaction = _db.Database.BeginTransaction();

        assignment.Number = $"TMP-{Guid.NewGuid():N}"[..20];
        _db.Assignments.Add(assignment);
        _db.SaveChanges();

        var year = assignment.CreatedAt.Year;
        assignment.Number = $"ПОР-{year}-{assignment.Id:D4}";

        _db.StatusLogs.Add(new StatusLog
        {
            AssignmentId = assignment.Id,
            UserId = actorUserId,
            OldStatus = null,
            NewStatus = assignment.Status,
            ChangedAt = assignment.CreatedAt
        });

        _db.SaveChanges();
        transaction.Commit();

        return assignment;
    }

    public void UpdateWithStatusLog(Assignment assignment, StatusLog? statusLog)
    {
        using var transaction = _db.Database.BeginTransaction();

        _db.Assignments.Update(assignment);
        if (statusLog is not null)
        {
            _db.StatusLogs.Add(statusLog);
        }

        _db.SaveChanges();
        transaction.Commit();
    }
}
