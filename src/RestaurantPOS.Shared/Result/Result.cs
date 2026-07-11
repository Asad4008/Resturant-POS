namespace RestaurantPOS.Shared.Result;

/// <summary>
/// Represents the outcome of an operation — either a success with a value,
/// or a failure with a list of error messages.
/// 
/// WHY: Every service method returns Result&lt;T&gt; instead of throwing exceptions
/// for business-rule failures. This keeps control flow predictable and forces
/// callers to handle both outcomes explicitly.
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; private set; }
    public IReadOnlyList<string> Errors { get; private set; } = [];

    private Result() { }

    public static Result<T> Success(T value) =>
        new() { IsSuccess = true, Value = value };

    public static Result<T> Failure(string error) =>
        new() { IsSuccess = false, Errors = [error] };

    public static Result<T> Failure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, Errors = errors.ToList() };

    /// <summary>
    /// Transforms the value if successful; propagates failure otherwise.
    /// Enables functional-style chaining without null checks.
    /// </summary>
    public Result<TNext> Map<TNext>(Func<T, TNext> mapper) =>
        IsSuccess
            ? Result<TNext>.Success(mapper(Value!))
            : Result<TNext>.Failure(Errors);

    /// <summary>
    /// Executes an action only on success — useful for logging, notifications.
    /// </summary>
    public Result<T> OnSuccess(Action<T> action)
    {
        if (IsSuccess) action(Value!);
        return this;
    }

    /// <summary>
    /// Executes an action only on failure — useful for UI error display.
    /// </summary>
    public Result<T> OnFailure(Action<IReadOnlyList<string>> action)
    {
        if (IsFailure) action(Errors);
        return this;
    }

    public override string ToString() =>
        IsSuccess ? $"Success({Value})" : $"Failure({string.Join(", ", Errors)})";
}

/// <summary>
/// Non-generic Result for operations that don't return a value (void-equivalent).
/// Use for commands: Create, Update, Delete.
/// </summary>
public class Result
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyList<string> Errors { get; private set; } = [];

    private Result() { }

    public static Result Success() => new() { IsSuccess = true };

    public static Result Failure(string error) =>
        new() { IsSuccess = false, Errors = [error] };

    public static Result Failure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, Errors = errors.ToList() };

    public Result OnSuccess(Action action)
    {
        if (IsSuccess) action();
        return this;
    }

    public Result OnFailure(Action<IReadOnlyList<string>> action)
    {
        if (IsFailure) action(Errors);
        return this;
    }

    public override string ToString() =>
        IsSuccess ? "Success" : $"Failure({string.Join(", ", Errors)})";
}
