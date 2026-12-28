using System.ComponentModel.DataAnnotations;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Represents a user's investment portfolio.
/// </summary>
public sealed class Portfolio : BaseEntity
{
    public long Id { get; init; }

    [Required]
    public required long UserId { get; init; }

    public User User { get; init; } = null!;

    [Required, MaxLength(64)]
    public required string Name { get; init; }

    private Portfolio()
    {
    }

    public static Result<Portfolio> Create(long id, long userId, string name)
    {
        if (id < 0)
            throw new ArgumentException("Invalid id");

        var row = new Portfolio()
        {
            Id = id,
            UserId = userId,
            Name = name.Trim(),
        };
        var result = Validate(row);

        return result.IsSuccess
            ? Result<Portfolio>.Ok(row)
            : Result<Portfolio>.Fail(result.Error!.Message, result.Error.Code);
    }
}
