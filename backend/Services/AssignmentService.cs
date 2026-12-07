using backend.Dtos;
using backend.Models;
using backend.Repositories;

namespace backend.Services;

public class AssignmentService : IAssignmentService
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.Ordinal)
    {
        "New",
        "InProgress",
        "Closed",
        "Cancelled"
    };

    private readonly IAssignmentRepository _repository;

    public AssignmentService(IAssignmentRepository repository)
    {
        _repository = repository;
    }

    public string GetApplicationName() => "TaskControl (ПАО «Таттелеком» — ЕЦУиМС)";

    public string GetLabStageNote() => "ЛР7–ЛР10: REST API + PostgreSQL (EF Core, Repository, строгая валидация, авторизация /info)";

    public IReadOnlyList<AssignmentResponse> GetAll()
    {
        var now = DateTimeOffset.UtcNow;
        return _repository.GetAllOrderedByCreatedDesc()
            .Select(a => MapToResponse(a, now))
            .ToList();
    }

    public AssignmentResponse? GetById(int id)
    {
        var item = _repository.GetByIdWithLogs(id);
        return item is null ? null : MapToResponse(item, DateTimeOffset.UtcNow);
    }

    public ServiceResult<AssignmentResponse> Create(CreateAssignmentRequest request, int? currentUserId)
    {
        var cleanTitle = request.Title.Trim();
        var cleanDescription = request.Description.Trim();
        var departmentId = request.ResolvedDepartmentId;

        var errors = new Dictionary<string, string[]>();

        if (!_repository.DepartmentExists(departmentId))
        {
            errors["departmentId"] = new[] { $"Подразделение с id={departmentId} не существует в справочнике departments." };
        }

        // Issue #4 (1.4): убран хардкод createdByUserId = 1.
        // Приоритет: 1) переданный createdByUserId, 2) текущий авторизованный пользователь (X-User-Id), 3) первый руководитель из БД.
        User? creator = null;
        if (request.CreatedByUserId is > 0)
        {
            creator = _repository.GetUserById(request.CreatedByUserId.Value);
            if (creator is null)
            {
                errors["createdByUserId"] = new[] { $"Пользователь-создатель с id={request.CreatedByUserId.Value} не найден." };
            }
        }
        else if (currentUserId is > 0)
        {
            creator = _repository.GetUserById(currentUserId.Value);
            if (creator is null)
            {
                errors["createdByUserId"] = new[] { $"Текущий пользователь с id={currentUserId.Value} не найден." };
            }
        }
        else
        {
            creator = _repository.GetDefaultManager();
            if (creator is null)
            {
                errors["createdByUserId"] = new[] { "В системе не зарегистрирован ни один пользователь с ролью manager." };
            }
        }

        if (creator is not null && creator.Role != UserRoles.Manager)
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Выдавать поручения может только пользователь с ролью '{UserRoles.Manager}' (текущая роль: '{creator.Role}').");
        }

        var now = DateTimeOffset.UtcNow;
        var deadline = request.Deadline ?? now.AddDays(2);
        if (request.Deadline.HasValue && request.Deadline.Value <= now)
        {
            errors["deadline"] = new[] { "Срок исполнения (deadline) должен быть в будущем." };
        }

        if (errors.Count > 0)
        {
            return ServiceResult<AssignmentResponse>.Validation("Проверьте поля запроса.", errors);
        }

        var created = new Assignment
        {
            Title = cleanTitle,
            DepartmentId = departmentId,
            Description = cleanDescription,
            Status = "New",
            Urgent = request.Urgent,
            Deadline = deadline.ToUniversalTime(),
            CreatedAt = now,
            CreatedByUserId = creator!.Id,
            AssigneeUserId = null
        };

        // Issue #5 (1.5): создание, присвоение номера и запись в status_log выполняются в одной транзакции
        var saved = _repository.CreateInTransaction(created, creator.Id);
        return ServiceResult<AssignmentResponse>.Success(MapToResponse(saved, now));
    }

    public ServiceResult<AssignmentResponse> AssignUser(int id, AssignAssigneeRequest request, int? currentUserId)
    {
        var item = _repository.GetById(id);
        if (item is null)
        {
            return ServiceResult<AssignmentResponse>.NotFound($"Поручение с id={id} не найдено.");
        }

        if (item.Status is "Closed" or "Cancelled")
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Нельзя назначить исполнителя для завершённого поручения (статус '{item.Status}').");
        }

        var assignee = _repository.GetUserById(request.AssigneeUserId);
        if (assignee is null)
        {
            return ServiceResult<AssignmentResponse>.Validation(
                $"Пользователь с id={request.AssigneeUserId} не существует в таблице users.",
                new Dictionary<string, string[]>
                {
                    ["assigneeUserId"] = new[] { $"Пользователь с id={request.AssigneeUserId} не найден." }
                });
        }

        if (assignee.Role != UserRoles.Executor)
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Назначить исполнителем можно только пользователя с ролью '{UserRoles.Executor}' (указан '{assignee.Role}').");
        }

        if (assignee.DepartmentId.HasValue && assignee.DepartmentId.Value != item.DepartmentId)
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                "Исполнитель должен относиться к тому же подразделению, которому адресовано поручение.");
        }

        item.AssigneeUserId = assignee.Id;
        _repository.UpdateWithStatusLog(item, statusLog: null);

        return ServiceResult<AssignmentResponse>.Success(MapToResponse(item, DateTimeOffset.UtcNow));
    }

    public ServiceResult<AssignmentResponse> ChangeStatus(int id, ChangeStatusRequest request, int? currentUserId)
    {
        var newStatus = request.Status.Trim();

        if (!AllowedStatuses.Contains(newStatus))
        {
            return ServiceResult<AssignmentResponse>.Validation(
                "Недопустимый статус. Допустимые значения: New, InProgress, Closed, Cancelled.",
                new Dictionary<string, string[]>
                {
                    ["status"] = new[] { "Допустимые статусы: New, InProgress, Closed, Cancelled." }
                });
        }

        var item = _repository.GetById(id);
        if (item is null)
        {
            return ServiceResult<AssignmentResponse>.NotFound($"Поручение с id={id} не найдено.");
        }

        if (item.Status is "Closed" or "Cancelled")
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Поручение уже находится в конечном статусе '{item.Status}', обратные переходы запрещены.");
        }

        // Бизнес-правило: нельзя переводить запись в InProgress, пока исполнитель не назначен -> 409 Conflict
        if (newStatus == "InProgress" && item.AssigneeUserId is null)
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                "Нельзя перевести поручение в статус InProgress, пока не назначен исполнитель (assigneeUserId).");
        }

        if (newStatus == "Closed" && item.Status != "InProgress")
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                "Закрыть (Closed) можно только поручение, находящееся в статусе InProgress.");
        }

        var now = DateTimeOffset.UtcNow;
        var oldStatus = item.Status;
        item.Status = newStatus;

        if (newStatus == "InProgress" && item.StartedAt is null)
        {
            item.StartedAt = now;
        }
        else if (newStatus == "Closed")
        {
            item.ClosedAt = now;
        }

        var actorId = ResolveActorUserId(currentUserId, item);
        var logEntry = new StatusLog
        {
            AssignmentId = item.Id,
            UserId = actorId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedAt = now
        };

        _repository.UpdateWithStatusLog(item, logEntry);

        return ServiceResult<AssignmentResponse>.Success(MapToResponse(item, now));
    }

    public IReadOnlyList<DepartmentResponse> GetDepartments()
    {
        return _repository.GetAllDepartments()
            .Select(d => new DepartmentResponse
            {
                Id = d.Id,
                Code = d.Code,
                Name = d.Name
            })
            .ToList();
    }

    public DepartmentResponse? GetDepartmentById(int id)
    {
        var dep = _repository.GetDepartmentById(id);
        return dep is null
            ? null
            : new DepartmentResponse { Id = dep.Id, Code = dep.Code, Name = dep.Name };
    }

    public IReadOnlyList<UserResponse> GetUsers(string? role = null, int? departmentId = null)
    {
        return _repository.GetUsers(role, departmentId)
            .Select(MapUserToResponse)
            .ToList();
    }

    public UserResponse? GetUserById(int id)
    {
        var user = _repository.GetUserById(id);
        return user is null ? null : MapUserToResponse(user);
    }

    private int ResolveActorUserId(int? currentUserId, Assignment assignment)
    {
        if (currentUserId is > 0 && _repository.GetUserById(currentUserId.Value) is not null)
        {
            return currentUserId.Value;
        }

        if (assignment.AssigneeUserId.HasValue)
        {
            return assignment.AssigneeUserId.Value;
        }

        return assignment.CreatedByUserId;
    }

    private static UserResponse MapUserToResponse(User u) => new()
    {
        Id = u.Id,
        FullName = u.FullName,
        Login = u.Login,
        Email = u.Email,
        Role = u.Role,
        DepartmentId = u.DepartmentId
    };

    private static AssignmentResponse MapToResponse(Assignment item, DateTimeOffset now)
    {
        var isOverdue = item.Status == "Closed"
            ? (item.ClosedAt.HasValue && item.ClosedAt.Value > item.Deadline)
            : (item.Status is "New" or "InProgress" && now > item.Deadline);

        return new AssignmentResponse
        {
            Id = item.Id,
            Number = item.Number,
            Title = item.Title,
            DepartmentId = item.DepartmentId,
            SiteId = item.DepartmentId,
            Description = item.Description,
            Status = item.Status,
            Urgent = item.Urgent,
            Deadline = item.Deadline,
            CreatedAt = item.CreatedAt,
            StartedAt = item.StartedAt,
            ClosedAt = item.ClosedAt,
            CreatedByUserId = item.CreatedByUserId,
            AssigneeUserId = item.AssigneeUserId,
            IsOverdue = isOverdue,
            StatusLogs = item.StatusLogs
                .Select(l => new StatusLogItemDto
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    OldStatus = l.OldStatus,
                    NewStatus = l.NewStatus,
                    ChangedAt = l.ChangedAt
                })
                .ToList()
        };
    }
}
