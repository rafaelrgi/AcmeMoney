using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AcmeMoney.Infra.Repositories;

public sealed class AssetRepository(Db db) : IAssetRepository
{
    public async Task<Asset?> FindByTicker(string ticker)
    {
        var row = await db.Assets.AsNoTracking().SingleOrDefaultAsync(x => x.Ticker == ticker);
        return row;
    }

    public async Task<Asset> Save(Asset row)
    {
        if (row.Id > 0)
        {
            db.Assets.Update(row);
        }
        else
        {
            await db.Assets.AddAsync(row);
        }
        await db.SaveChangesAsync();
        return row;
    }

    public async Task<List<Asset>> FindAll()
    {
        return await db.Assets.AsQueryable().OrderBy(x => x.Ticker).AsNoTracking().ToListAsync();
    }

    public async Task<Asset?> FindById(long id)
    {
        return await db.Assets
            .AsQueryable()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .SingleOrDefaultAsync();
    }


    public async Task<Result> Delete(long id)
    {
        try
        {
            var row = await FindById(id);
            if (row == null)
                return Result.Fail(ErrorCodes.NotFound);
            db.Assets.Remove(row);
            await db.SaveChangesAsync();
            return Result.Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return Result.Fail(ErrorCodes.Failure);
        }
    }
}
