using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;

namespace AcmeMoney.Domain.Interfaces;

public interface IPortfolioRepository
{
    Task<Portfolio?> FindByName(long userId, string name);
    Task<Portfolio> Save(Portfolio row);
    Task<List<Portfolio>> FindAll();
    Task<Portfolio?> FindById(long id);
    Task<Result> Delete(long id);
}
