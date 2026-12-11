using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Represents an application user.
/// </summary>
public sealed class User : BaseEntity
{
    public long Id { get; init; }

    [Required, MaxLength(128)] public required string Name { get; init; }

    [Required, MaxLength(128)] public required string Email { get; init; }

    [Required, MaxLength(64)] public required string Password { get; init; }
}
