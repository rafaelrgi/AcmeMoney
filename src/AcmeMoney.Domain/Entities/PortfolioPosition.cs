using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Represents the current position of an asset within a portfolio - snapshot
/// </summary>
public sealed class PortfolioPosition : BaseEntity
{
    public long Id { get; init; }

    [Required] public long PortfolioId { get; init; }

    public required Portfolio Portfolio { get; init; }

    [Required] public long AssetId { get; init; }

    public required Asset Asset { get; init; }

    [Required, Range(0d, double.MaxValue)] public decimal Quantity { get; init; }

    [Required, Range(0d, double.MaxValue)] public decimal AveragePrice { get; init; }

    [Required, Range(0d, double.MaxValue)] public decimal Total { get; init; }

    [Required] public DateOnly UpdatedAt { get; init; }
}
