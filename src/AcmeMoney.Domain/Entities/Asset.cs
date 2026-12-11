using System.ComponentModel.DataAnnotations;

namespace AcmeMoney.Domain.Entities;

public enum AssetClass
{
    Stock,
    Fii,
    Etf,
    Bdr,
    FixedIncome,
    Treasure,
    Crypto
}

public sealed class Asset : BaseEntity
{
    public long Id { get; init; }

    [Required] public AssetClass AssetClass { get; init; }

    [Required, MaxLength(16)] public required string Ticker { get; init; }

    [Required, MaxLength(256)] public required string Name { get; init; }

    [Required, Length(3, 3)] public required string Currency { get; init; } = "BRL";
}
