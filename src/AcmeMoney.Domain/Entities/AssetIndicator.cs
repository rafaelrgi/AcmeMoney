using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

public sealed class AssetIndicator : BaseEntity
{
    public long Id { get; init; }

    [Required] public long AssetId { get; init; }

    public required Asset Asset { get; init; }

    [Required, Length(3, 3)] public required string Currency { get; init; } = "BRL";

    [Range(0d, double.MaxValue)]public decimal DividendYield { get; init; }

    [Range(0d, double.MaxValue)]public decimal PriceToEarnings { get; init; }

    [Range(0d, double.MaxValue)]public decimal PriceToBook { get; init; }

    [Required] public DateOnly UpdatedAt { get; init; }
}
