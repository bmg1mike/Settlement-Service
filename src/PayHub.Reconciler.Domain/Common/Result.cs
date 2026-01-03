namespace PayHub.Reconciler.Domain.Common;

/// <summary>
/// Represents the result of an operation that can succeed or fail
/// </summary>
/// <typeparam name="T">The type of the value returned on success</typeparam>
public class Result<T>
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the value returned by the operation (only available if successful)
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Gets the error message (only available if failed)
    /// </summary>
    public string? Error { get; }

    /// <summary>
    /// Gets additional error details
    /// </summary>
    public Dictionary<string, string[]>? Errors { get; }

    private Result(bool isSuccess, T? value, string? error, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        Errors = errors;
    }

    /// <summary>
    /// Creates a successful result with a value
    /// </summary>
    public static Result<T> Success(T value) => new(true, value, null);

    /// <summary>
    /// Creates a failed result with an error message
    /// </summary>
    public static Result<T> Failure(string error) => new(false, default, error);

    /// <summary>
    /// Creates a failed result with validation errors
    /// </summary>
    public static Result<T> Failure(Dictionary<string, string[]> errors)
        => new(false, default, "Validation failed", errors);

    /// <summary>
    /// Executes an action if the result is successful
    /// </summary>
    public Result<T> OnSuccess(Action<T> action)
    {
        if (IsSuccess && Value != null)
        {
            action(Value);
        }
        return this;
    }

    /// <summary>
    /// Executes an action if the result is a failure
    /// </summary>
    public Result<T> OnFailure(Action<string> action)
    {
        if (IsFailure && Error != null)
        {
            action(Error);
        }
        return this;
    }

    /// <summary>
    /// Maps the success value to a new type
    /// </summary>
    public Result<TNew> Map<TNew>(Func<T, TNew> mapper)
    {
        if (IsFailure)
        {
            return Result<TNew>.Failure(Error ?? "Unknown error");
        }

        return Result<TNew>.Success(mapper(Value!));
    }

    /// <summary>
    /// Binds the result to a new result-producing function
    /// </summary>
    public Result<TNew> Bind<TNew>(Func<T, Result<TNew>> binder)
    {
        if (IsFailure)
        {
            return Result<TNew>.Failure(Error ?? "Unknown error");
        }

        return binder(Value!);
    }
}

/// <summary>
/// Represents the result of an operation without a return value
/// </summary>
public class Result
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the error message (only available if failed)
    /// </summary>
    public string? Error { get; }

    /// <summary>
    /// Gets additional error details
    /// </summary>
    public Dictionary<string, string[]>? Errors { get; }

    private Result(bool isSuccess, string? error, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors;
    }

    /// <summary>
    /// Creates a successful result
    /// </summary>
    public static Result Success() => new(true, null);

    /// <summary>
    /// Creates a failed result with an error message
    /// </summary>
    public static Result Failure(string error) => new(false, error);

    /// <summary>
    /// Creates a failed result with validation errors
    /// </summary>
    public static Result Failure(Dictionary<string, string[]> errors)
        => new(false, "Validation failed", errors);

    /// <summary>
    /// Executes an action if the result is successful
    /// </summary>
    public Result OnSuccess(Action action)
    {
        if (IsSuccess)
        {
            action();
        }
        return this;
    }

    /// <summary>
    /// Executes an action if the result is a failure
    /// </summary>
    public Result OnFailure(Action<string> action)
    {
        if (IsFailure && Error != null)
        {
            action(Error);
        }
        return this;
    }
}
