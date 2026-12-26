namespace AcmeMoney.Domain.Common;

/// <summary>
/// Defines standard error categories for failed operations.
/// </summary>
public enum ErrorCodes
{
    General = -1,
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
    Failure
}

/// <summary>
/// Represents the error details of a failed operation.
/// </summary>
/// <param name="Code">The category of the failure.</param>
/// <param name="Message">The description of the failure.</param>
public record Error(ErrorCodes Code = ErrorCodes.General, string? Message = null);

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
    /// Gets the error details when the operation failed; otherwise <see langword="null"/>.
    /// </summary>
    public Error? Error { get; }

    private Result(bool isSuccess, string? errorMessage = null, ErrorCodes? errorCode = null)
    {
        if (!isSuccess && string.IsNullOrWhiteSpace(errorMessage) || isSuccess && !string.IsNullOrWhiteSpace(errorMessage))
            throw new ArgumentNullException(nameof(errorMessage));
        IsSuccess = isSuccess;
        Error = IsSuccess ? null : new Error(errorCode ?? ErrorCodes.General, errorMessage ?? $"{errorCode}");
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <returns>A result indicating success.</returns>
    public static Result Ok()
    {
        return new Result(true);
    }

    /// <summary>
    /// Creates a failed result with the specified error message and error code.
    /// </summary>
    /// <param name="errorMessage">The description of the failure.</param>
    /// <param name="errorCode">The category of the failure. Defaults to <see cref="ErrorCodes.General"/>.</param>
    /// <returns>A result indicating failure.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="errorMessage"/> is <see langword="null"/>, empty, or whitespace.
    /// </exception>
    public static Result Fail(string errorMessage, ErrorCodes errorCode = ErrorCodes.General)
    {
        return new Result(false, errorMessage, errorCode);
    }

    /// <summary>
    /// Creates a failed result using the specified error code.
    /// </summary>
    /// <param name="errorCode">The category of the failure. Its name is used as the error message.</param>
    /// <returns>A result indicating failure.</returns>
    public static Result Fail(ErrorCodes errorCode)
    {
        return new Result(false, $"{errorCode}", errorCode);
    }
}

/// <summary>
/// Represents the outcome of an operation that produces a value of type <typeparamref name="T"/> on success.
/// </summary>
/// <typeparam name="T">The reference type of the value produced on success.</typeparam>
public readonly record struct Result<T> where T : class
{
    private Result(T? value, bool success = true, string? errorMessage = null, ErrorCodes? errorCode = null)
    {
        Value = value;
        IsSuccess = success;
        Error = IsSuccess ? null : new Error(errorCode ?? ErrorCodes.General, errorMessage ?? $"{errorCode}");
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
    /// Gets the error details when the operation failed; otherwise <see langword="null"/>.
    /// </summary>
    public Error? Error { get; }

    /// <summary>
    /// Creates a successful result containing the specified value.
    /// </summary>
    /// <param name="value">The value produced by the operation.</param>
    /// <returns>A successful result containing <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public static Result<T> Ok(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(value);
    }

    /// <summary>
    /// Creates a failed result with the specified error message and error code.
    /// </summary>
    /// <param name="errorMessage">The description of the failure.</param>
    /// <param name="errorCode">The category of the failure. Defaults to <see cref="ErrorCodes.General"/>.</param>
    /// <returns>A failed result containing the specified error details.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="errorMessage"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="errorMessage"/> is empty or whitespace.
    /// </exception>
    public static Result<T> Fail(string? errorMessage, ErrorCodes errorCode = ErrorCodes.General)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new Result<T>(null, false, errorMessage, errorCode);
    }

    /// <summary>
    /// Creates a failed result using the specified error code.
    /// </summary>
    /// <param name="errorCode">The category of the failure. Its name is used as the error message.</param>
    /// <returns>A result indicating failure.</returns>
    public static Result<T> Fail(ErrorCodes errorCode)
    {
        return new Result<T>(null, false, null, errorCode);
    }
}
