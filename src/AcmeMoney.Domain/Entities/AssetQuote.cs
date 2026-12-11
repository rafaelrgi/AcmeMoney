using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Represents the quoted price of an asset on a specific date.
/// </summary>
public sealed class AssetQuote : BaseEntity
{
    public long Id { get; init; }

    [Required] public long AssetId { get; init; }

    public required Asset Asset { get; init; }

    [Required] public DateOnly Date { get; init; }

    [Required, Length(3, 3)] public required string Currency { get; init; } = "BRL";

    [Required, Range(0d, double.MaxValue)] public decimal Price { get; init; }
}
