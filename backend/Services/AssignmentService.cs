using backend.Dtos;
using backend.Models;
using backend.Stores;

namespace backend.Services;

public class AssignmentService(IAssignmentStore store, IUserStore users) : IAssignmentService
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.Ordinal)
    {
        "New",
        "InProgress",
        "Closed",
        "Cancelled"
    };

    public string GetApplicationName() => "TaskControl (ПАО «Таттелеком» — ЕЦУиМС)";

    public string GetLabStageNote() => "ЛР7–ЛР12: REST API + PostgreSQL (EF Core, Store, строгая валидация, авторизация, CORS)";

    public async Task<IReadOnlyList<AssignmentResponse>> GetAllAsync(AssignmentFilter filter, CancellationToken ct = default)
    {
        var items = await store.GetAllAsync(filter, ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<AssignmentResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await store.GetByIdAsync(id, ct);
        return item is null ? null : MapToResponse(item);
    }

    public async Task<ServiceResult<AssignmentResponse>> CreateAsync(
        CreateAssignmentRequest request,
        int createdByUserId,
        CancellationToken ct = default)
    {
        // Issue 1.4: проверяем, что пользователь из аутентифицированной сессии существует и имеет роль Manager
        var creator = await users.GetByIdAsync(createdByUserId, ct);
        if (creator is null)
        {
            return ServiceResult<AssignmentResponse>.Forbidden("Пользователь текущей сессии не найден.");
        }

        if (creator.Role != UserRoles.Manager)
        {
            return ServiceResult<AssignmentResponse>.Forbidden(
                $"Выдавать поручения может только руководитель (роль '{UserRoles.Manager}').");
        }

        // Issue 5.3: строгая валидация полей выполняется через DataAnnotations;
        // в сервисе остаются только бизнес-проверки существования ссылок в БД.
        if (!await store.DepartmentExistsAsync(request.DepartmentId, ct))
        {
            return ServiceResult<AssignmentResponse>.Validation(
                $"Подразделение с id={request.DepartmentId} не существует.",
                new Dictionary<string, string[]>
                {
                    ["departmentId"] = [$"Подразделение с id={request.DepartmentId} не найдено в справочнике departments."]
                });
        }

        var now = DateTimeOffset.UtcNow;
        var created = new Assignment
        {
            Number = $"TMP-{Guid.NewGuid():N}"[..20],
            Title = request.Title.Trim(),
            DepartmentId = request.DepartmentId,
            Description = request.Description.Trim(),
            Status = "New",
            CreatedAt = now,
            DueDate = request.DueDate?.ToUniversalTime(),
            CreatedByUserId = creator.Id,
            AssigneeUserId = null
        };

        // Issue 1.5: создание поручения и присвоение номера ПОР-ГГГГ-NNNN обёрнуты в явную транзакцию
        await using var tx = await store.BeginTransactionAsync(ct);
        await store.AddAsync(created, ct);
        await store.SaveChangesAsync(ct);

        created.Number = $"ПОР-{now.Year}-{created.Id:D4}";
        await store.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return ServiceResult<AssignmentResponse>.Success(MapToResponse(created));
    }

    public async Task<ServiceResult<AssignmentResponse>> AssignUserAsync(
        int id,
        AssignAssigneeRequest request,
        CancellationToken ct = default)
    {
        var item = await store.GetByIdAsync(id, ct);
        if (item is null)
        {
            return ServiceResult<AssignmentResponse>.NotFound($"Поручение с id={id} не найдено.");
        }

        if (item.Status is "Closed" or "Cancelled")
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Нельзя назначить исполнителя для завершённого поручения (статус '{item.Status}').");
        }

        var assignee = await users.GetByIdAsync(request.AssigneeUserId, ct);
        if (assignee is null)
        {
            return ServiceResult<AssignmentResponse>.Validation(
                $"Пользователь с id={request.AssigneeUserId} не существует.",
                new Dictionary<string, string[]>
                {
                    ["assigneeUserId"] = [$"Пользователь с id={request.AssigneeUserId} не найден."]
                });
        }

        if (assignee.Role != UserRoles.Executor)
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Назначить исполнителем можно только пользователя с ролью '{UserRoles.Executor}'.");
        }

        item.AssigneeUserId = assignee.Id;
        await store.SaveChangesAsync(ct);

        return ServiceResult<AssignmentResponse>.Success(MapToResponse(item));
    }

    public async Task<ServiceResult<AssignmentResponse>> ChangeStatusAsync(
        int id,
        ChangeStatusRequest request,
        CancellationToken ct = default)
    {
        var newStatus = request.Status.Trim();
        if (!AllowedStatuses.Contains(newStatus))
        {
            return ServiceResult<AssignmentResponse>.Validation(
                "Недопустимый статус. Разрешены: New, InProgress, Closed, Cancelled.",
                new Dictionary<string, string[]>
                {
                    ["status"] = ["Допустимые статусы: New, InProgress, Closed, Cancelled."]
                });
        }

        var item = await store.GetByIdAsync(id, ct);
        if (item is null)
        {
            return ServiceResult<AssignmentResponse>.NotFound($"Поручение с id={id} не найдено.");
        }

        if (item.Status is "Closed" or "Cancelled")
        {
            return ServiceResult<AssignmentResponse>.Conflict(
                $"Поручение уже находится в конечном статусе '{item.Status}', обратные переходы запрещены.");
        }

        // Issue 1.3 + правило процесса (ЛР8): lifecycle-поля и проверка исполнителя
        if (newStatus == "InProgress")
        {
            if (item.AssigneeUserId is null)
            {
                return ServiceResult<AssignmentResponse>.Conflict(
                    "Нельзя перевести поручение в статус InProgress, пока не назначен исполнитель (assigneeUserId).");
            }

            item.StartedAt ??= DateTimeOffset.UtcNow;
        }

        if (newStatus == "Closed")
        {
            if (item.Status != "InProgress")
            {
                return ServiceResult<AssignmentResponse>.Conflict(
                    "Закрыть (Closed) можно только поручение из статуса InProgress.");
            }

            item.ClosedAt = DateTimeOffset.UtcNow;
        }

        if (newStatus == "Cancelled")
        {
            if (string.IsNullOrWhiteSpace(request.CancelReason))
            {
                return ServiceResult<AssignmentResponse>.Validation(
                    "Причина отмены обязательна",
                    new Dictionary<string, string[]>
                    {
                        ["cancelReason"] = ["Укажите причину отмены поручения (cancelReason)."]
                    });
            }

            item.CancelReason = request.CancelReason.Trim();
        }

        item.Status = newStatus;
        await store.SaveChangesAsync(ct);

        return ServiceResult<AssignmentResponse>.Success(MapToResponse(item));
    }

    public async Task<IReadOnlyList<DepartmentResponse>> GetAllDepartmentsAsync(CancellationToken ct = default)
    {
        var deps = await store.GetAllDepartmentsAsync(ct);
        return deps.Select(d => new DepartmentResponse
        {
            Id = d.Id,
            Code = d.Code,
            Name = d.Name
        }).ToList();
    }

    public async Task<IReadOnlyList<UserResponse>> GetExecutorsAsync(CancellationToken ct = default)
    {
        var list = await users.GetExecutorsAsync(ct);
        return list.Select(u => new UserResponse
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role
        }).ToList();
    }

    private static AssignmentResponse MapToResponse(Assignment item) => new()
    {
        Id = item.Id,
        Number = item.Number,
        Title = item.Title,
        DepartmentId = item.DepartmentId,
        Description = item.Description,
        Status = item.Status,
        CreatedAt = item.CreatedAt,
        DueDate = item.DueDate,
        StartedAt = item.StartedAt,
        ClosedAt = item.ClosedAt,
        CancelReason = item.CancelReason,
        CreatedByUserId = item.CreatedByUserId,
        AssigneeUserId = item.AssigneeUserId
    };
}
