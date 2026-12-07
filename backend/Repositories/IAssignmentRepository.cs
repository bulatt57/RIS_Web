using backend.Models;

namespace backend.Repositories;

/// <summary>
/// Репозиторий для работы с поручениями, справочниками и журналом статусов.
/// Изолирует слой бизнес-логики (AssignmentService) от прямых вызовов AppDbContext.
/// </summary>
public interface IAssignmentRepository
{
    IReadOnlyList<Assignment> GetAllOrderedByCreatedDesc();
    Assignment? GetById(int id);
    Assignment? GetByIdWithLogs(int id);
    bool DepartmentExists(int departmentId);
    User? GetUserById(int userId);
    User? GetDefaultManager();
    IReadOnlyList<Department> GetAllDepartments();
    Department? GetDepartmentById(int id);
    IReadOnlyList<User> GetUsers(string? role = null, int? departmentId = null);
    Assignment CreateInTransaction(Assignment assignment, int actorUserId);
    void UpdateWithStatusLog(Assignment assignment, StatusLog? statusLog);
}
