using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AcmeMoney.Infra.Repositories;

public sealed class PortfolioRepository(Db db) : IPortfolioRepository
{
    public async Task<Portfolio?> FindByName(long userId, string name)
    {
        var row = await db.Portfolios.AsNoTracking().SingleOrDefaultAsync(x => x.Id == userId && x.Name == name);
        return row;
    }

    public async Task<Portfolio> Save(Portfolio row)
    {
        if (row.Id > 0)
        {
            db.Portfolios.Update(row);
        }
        else
        {
            await db.Portfolios.AddAsync(row);
        }
        await db.SaveChangesAsync();
        return row;
    }

    public async Task<List<Portfolio>> FindAll()
    {
        return await db.Portfolios.AsQueryable().OrderBy(x => x.Name).AsNoTracking().ToListAsync();
    }

    public async Task<Portfolio?> FindById(long id)
    {
        return await db.Portfolios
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
            db.Portfolios.Remove(row);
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
