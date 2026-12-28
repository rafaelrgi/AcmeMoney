using AcmeMoney.Domain.Entities;

namespace AcmeMoney.Application.Dtos;

public sealed record PortfolioRequest(
    long Id,
    long UserId,
    string Name
);

public sealed record PortfolioResponse(long Id, long UserId, string Name)
{
    public static PortfolioResponse FromEntity(Portfolio x) => new(x.Id, x.UserId, x.Name);
}
