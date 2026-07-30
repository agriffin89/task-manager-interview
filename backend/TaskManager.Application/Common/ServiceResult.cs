namespace TaskManager.Application.Common;

public sealed record ServiceResult<T>(bool Success, T? Value, string? Error, ServiceErrorType ErrorType)
{
    public static ServiceResult<T> Ok(T value) => new(true, value, null, ServiceErrorType.None);
    public static ServiceResult<T> Fail(string error, ServiceErrorType type) => new(false, default, error, type);
}

public enum ServiceErrorType { None, Validation, NotFound, Conflict, Unauthorized }
