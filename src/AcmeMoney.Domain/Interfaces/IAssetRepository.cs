using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;

namespace AcmeMoney.Domain.Interfaces;

public interface IAssetRepository
{
    Task<Asset?> FindByTicker(string ticker);
    Task<Asset> Save(Asset row);
    Task<List<Asset>> FindAll();
    Task<Asset?> FindById(long id);
    Task<Result> Delete(long id);
}
