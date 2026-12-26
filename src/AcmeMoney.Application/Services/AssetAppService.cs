using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;

namespace AcmeMoney.Application.Services;

public class AssetAppService : IAssetAppService
{
    private readonly IAssetRepository _repository;

    public AssetAppService(IAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<AssetResponse>> Save(AssetRequest request)
    {
        var assetClass = Asset.GetClass(request.Class);
        if (assetClass == AssetClass.Invalid)
            return Result<AssetResponse>.Fail("Invalid asset class");

        var result = Asset.Create(request.Id, request.Name, request.Ticker, assetClass, request.Currency);
        if (! result.IsSuccess)
            return Result<AssetResponse>.Fail(result.Error!.Message, result.Error!.Code);

        var asset = result.Value!;
        if (IsInserting(asset))
        {
            var row = await _repository.FindByTicker(asset.Ticker);
            if (row is not null)
                return Result<AssetResponse>.Fail("Asset already exists");
        }

        try
        {
            var row = await _repository.Save(asset);
            return Result<AssetResponse>.Ok(AssetResponse.FromEntity(asset));
        }
        catch (Exception e)
        {
            Console.WriteLine($"Save Asset: {e.Message}");
            return Result<AssetResponse>.Fail("Failed to save Asset");
        }
    }

    public async Task<Result<AssetResponse[]>> Get()
    {
        var rows = await _repository.FindAll();
        var response = rows.Select(AssetResponse.FromEntity).ToArray();
        return Result<AssetResponse[]>.Ok(response);
    }

    public async Task<Result<AssetResponse>> Get(long id)
    {
        if (id <= 0)
            return Result<AssetResponse>.Fail(ErrorCodes.Validation);
        var row = await _repository.FindById(id);
        if (row is null)
            return Result<AssetResponse>.Fail(ErrorCodes.NotFound);

        var response = AssetResponse.FromEntity(row);
        return Result<AssetResponse>.Ok(response);
    }

    public async Task<Result> Delete(long id)
    {
        if (id <= 0)
            return Result.Fail(ErrorCodes.Validation);
        var result = await _repository.Delete(id);
        return result;
    }

    private static bool IsInserting(Asset asset)
    {
        return asset.Id == 0;
    }
}
