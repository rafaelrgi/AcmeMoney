using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

/// <summary>
/// Defines the supported types of portfolio transactions.
/// </summary>
public enum TransactionType
{
    Buy,
    Sale,
    Income,
    BonusShare,
    Split,
    ReverseSplit
}

/// <summary>
/// Represents a transaction recorded in a portfolio for a specific asset.
/// </summary>
public sealed class Transaction : BaseEntity
{
    public long Id { get; init; }

    [Required] public long PortfolioId { get; init; }

    public required Portfolio Portfolio { get; init; }

    [Required] public long AssetId { get; init; }

    public required Asset Asset { get; init; }

    [Required] public DateOnly Date { get; init; }

    [Required] public TransactionType Type { get; init; }

    [Required, Range(0d, double.MaxValue)] public decimal Quantity { get; init; }

    [Required, Range(0d, double.MaxValue)] public decimal UnitPrice { get; init; }

    [Required, Range(0d, double.MaxValue)] public decimal Fees { get; init; } = 0m;

    [Required, Length(3, 3)] public required string Currency { get; init; } = "BRL";

    public string? IdempotenceKey { get; init; }
}
