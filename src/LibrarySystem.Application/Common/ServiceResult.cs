namespace LibrarySystem.Application.Common;

public enum ServiceErrorType
{
    None,
    NotFound,
    Conflict,
    Validation
}

public sealed record ServiceResult(bool Succeeded, ServiceErrorType ErrorType = ServiceErrorType.None, string? ErrorKey = null)
{
    public static ServiceResult Success() => new(true);
    public static ServiceResult NotFound(string key = "NotFound") => new(false, ServiceErrorType.NotFound, key);
    public static ServiceResult Conflict(string key) => new(false, ServiceErrorType.Conflict, key);
    public static ServiceResult ValidationError(string key) => new(false, ServiceErrorType.Validation, key);
}

public sealed record ServiceResult<T>(bool Succeeded, T? Value = default, ServiceErrorType ErrorType = ServiceErrorType.None, string? ErrorKey = null)
{
    public static ServiceResult<T> Success(T value) => new(true, value);
    public static ServiceResult<T> NotFound(string key = "NotFound") => new(false, default, ServiceErrorType.NotFound, key);
    public static ServiceResult<T> Conflict(string key) => new(false, default, ServiceErrorType.Conflict, key);
}