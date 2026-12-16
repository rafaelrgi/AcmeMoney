using System.ComponentModel.DataAnnotations;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Represents an application user.
/// </summary>
public sealed class User : BaseEntity
{
    public long Id { get; init; }

    [Required, MaxLength(128)] public required string Name { get; init; }

    [Required, MaxLength(128)] public required string Email { get; init; }

    [MaxLength(256)] public required string Password { get; init; }

    public static Result<User> Create(long id, string name, string email, string password)
    {
        if (id < 0)
            throw new ArgumentException("Invalid user id");
        if (string.IsNullOrEmpty(name))
            return Result<User>.Fail("Invalid name");
        if (string.IsNullOrEmpty(email) || !email.Contains('@') || !email.Contains('.'))
            return Result<User>.Fail("Invalid email");
        // new user: password required
        if (string.IsNullOrEmpty(password) && id == 0)
            return Result<User>.Fail("Invalid password");

        var user = new User()
        {
            Id = id,
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Password = password
        };
        var result = Validate(user);

        return result.IsSuccess
            ? Result<User>.Ok(user)
            : Result<User>.Fail(result.Error!.Message, result.Error.Code);
    }

    public static bool IsValidPassword(string password)
    {
        return (!string.IsNullOrWhiteSpace(password) && password.Length >= 4);
    }

    private User()
    {
    }
}
