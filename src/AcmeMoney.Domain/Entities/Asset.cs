using System.ComponentModel.DataAnnotations;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Domain.Entities;

public enum AssetClass
{
    Invalid,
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

    public required AssetClass Class { get; init; }

    [Required, MaxLength(16)] public required string Ticker { get; init; }

    [Required, MaxLength(256)] public required string Name { get; init; }

    [Required, Length(3, 3)] public required string Currency { get; init; }

    private Asset()
    {
    }

    public static Result<Asset> Create(long id, string name, string ticker, AssetClass assetClass, string? currency)
    {
        if (id < 0)
            throw new ArgumentException("Invalid id");

        var ast = new Asset()
        {
            Id = id,
            Name = name.Trim(),
            Ticker = ticker.Trim().ToUpperInvariant(),
            Class = assetClass,
            Currency = NormalizeCurrency(currency),
        };
        var result = Validate(ast);

        return result.IsSuccess
            ? Result<Asset>.Ok(ast)
            : Result<Asset>.Fail(result.Error!.Message, result.Error.Code);
    }

    private static string NormalizeCurrency(string? currency)
    {
        return string.IsNullOrWhiteSpace(currency) ? "BRL" : currency.Trim().ToUpperInvariant();
    }

    public static AssetClass GetClass(string assetClass)
    {
        return
            !Enum.TryParse<AssetClass>(assetClass, ignoreCase: true, out var result)
                ? AssetClass.Invalid
                : result;
    }
}
