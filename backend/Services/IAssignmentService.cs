using backend.Dtos;
using backend.Stores;

namespace backend.Services;

public enum OperationErrorType
{
    None,
    Validation,
    Forbidden,
    NotFound,
    Conflict
}

public class ServiceResult<T>
{
    public bool IsSuccess => ErrorType == OperationErrorType.None;
    public OperationErrorType ErrorType { get; init; } = OperationErrorType.None;
    public string ErrorMessage { get; init; } = string.Empty;
    public IDictionary<string, string[]>? ValidationErrors { get; init; }
    public T? Data { get; init; }

    public static ServiceResult<T> Success(T data) => new()
    {
        ErrorType = OperationErrorType.None,
        Data = data
    };

    public static ServiceResult<T> Validation(string message, IDictionary<string, string[]>? errors = null) => new()
    {
        ErrorType = OperationErrorType.Validation,
        ErrorMessage = message,
        ValidationErrors = errors
    };

    public static ServiceResult<T> Forbidden(string message) => new()
    {
        ErrorType = OperationErrorType.Forbidden,
        ErrorMessage = message
    };

    public static ServiceResult<T> NotFound(string message) => new()
    {
        ErrorType = OperationErrorType.NotFound,
        ErrorMessage = message
    };

    public static ServiceResult<T> Conflict(string message) => new()
    {
        ErrorType = OperationErrorType.Conflict,
        ErrorMessage = message
    };
}

public interface IAssignmentService
{
    string GetApplicationName();
    string GetLabStageNote();
    Task<IReadOnlyList<AssignmentResponse>> GetAllAsync(
        AssignmentFilter filter,
        int currentUserId,
        string currentUserRole,
        CancellationToken ct = default);
    Task<ServiceResult<AssignmentResponse>> GetByIdAsync(
        int id,
        int currentUserId,
        string currentUserRole,
        CancellationToken ct = default);
    Task<ServiceResult<AssignmentResponse>> CreateAsync(
        CreateAssignmentRequest request,
        int createdByUserId,
        CancellationToken ct = default);
    Task<ServiceResult<AssignmentResponse>> AssignUserAsync(
        int id,
        AssignAssigneeRequest request,
        CancellationToken ct = default);
    Task<ServiceResult<AssignmentResponse>> ChangeStatusAsync(
        int id,
        ChangeStatusRequest request,
        int currentUserId,
        string currentUserRole,
        CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentResponse>> GetAllDepartmentsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<UserResponse>> GetExecutorsAsync(CancellationToken ct = default);
}
