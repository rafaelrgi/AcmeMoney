using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Represents a user's investment portfolio.
/// </summary>
public sealed class Portfolio : BaseEntity
{
    public long Id { get; init; }

    [Required]
    public long UserId { get; init; }

    public required User User { get; init; }

    [Required, MaxLength(64)]
    public required string Name { get; init; }
}
