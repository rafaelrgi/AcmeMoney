using AcmeMoney.Domain.Entities;

namespace AcmeMoney.Application.Dtos;

public sealed record AssetRequest
(
    long Id, string Name, string Ticker, string Class, string Currency
);

public sealed record AssetResponse(long Id, string Name, string Ticker, string Class, string Currency)
{
    public static AssetResponse FromEntity(Asset x) => new(x.Id, x.Name, x.Ticker,  x.Class.ToString(), x.Currency);
}
