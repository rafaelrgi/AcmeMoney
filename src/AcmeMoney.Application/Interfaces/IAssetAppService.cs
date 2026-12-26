using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Application.Interfaces;

public interface IAssetAppService
{
    Task<Result<AssetResponse>> Save(AssetRequest request);
    Task<Result<AssetResponse[]>> Get();
    Task<Result<AssetResponse>> Get(long id);
    Task<Result> Delete(long id);
}
