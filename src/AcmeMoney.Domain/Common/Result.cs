namespace AcmeMoney.Domain.Common;

/// <summary>
/// Represents the outcome of an operation that does not produce a value.
/// </summary>
public record Result
{
    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the error description when the operation failed; otherwise <see langword="null"/>.
    /// </summary>
    public string? ErrorMessage { get; }

    private Result(bool isSuccess, string? errorMessage)
    {
        if (!isSuccess && string.IsNullOrWhiteSpace(errorMessage) || isSuccess && ! string.IsNullOrWhiteSpace(errorMessage))
            throw new ArgumentNullException(nameof(errorMessage));
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <returns>A result indicating success.</returns>
    public static Result Ok() => new(true, null);

    /// <summary>
    /// Creates a failed result with the specified error message.
    /// </summary>
    /// <param name="errorMessage">The description of the failure.</param>
    /// <returns>A result indicating failure.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="errorMessage"/> is <see langword="null"/>, empty, or whitespace.
    /// </exception>
    public static Result Fail(string errorMessage) => new(false, errorMessage);
}

/// <summary>
/// Represents the outcome of an operation that either produces a value or fails with an error message.
/// </summary>
/// <typeparam name="T">The reference type of the value produced on success.</typeparam>
public readonly record struct Result<T> where T : class
{
    private Result(T? value, bool success, string? errorMessage)
    {
        (Value, IsSuccess, ErrorMessage) = (value, success, errorMessage);
    }

    /// <summary>
    /// Gets the value produced by a successful operation; otherwise <see langword="null"/>.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the error description when the operation failed; otherwise <see langword="null"/>.
    /// </summary>
    public string? ErrorMessage { get; }

    /// <summary>
    /// Creates a successful result containing the specified value.
    /// </summary>
    /// <param name="value">The value produced by the operation.</param>
    /// <returns>A successful result containing <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public static Result<T> Ok(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(value, true, null);
    }

    /// <summary>
    /// Creates a failed result with the specified error message.
    /// </summary>
    /// <param name="errorMessage">The description of the failure.</param>
    /// <returns>A failed result containing <paramref name="errorMessage"/>.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="errorMessage"/> is <see langword="null"/>, empty, or whitespace.
    /// </exception>
    public static Result<T> Fail(string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new Result<T>(null, false, errorMessage);
    }
}
