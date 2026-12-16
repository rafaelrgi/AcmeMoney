using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AcmeMoney.Infra.Repositories;

public sealed class UserRepository(Db db) : IUserRepository
{
    public async Task<User?> FindByEmail(string email)
    {
        var row = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Email == email);
        return row;
    }

    public async Task<User> Save(User user)
    {
        if (user.Id > 0)
        {
            db.Users.Update(user);
            // update user: if password came empty do not change current password
            if (string.IsNullOrEmpty(user.Password))
                db.Entry(user).Property(x => x.Password).IsModified = false;
        }
        else
        {
            await db.Users.AddAsync(user);
        }

        await db.SaveChangesAsync();
        return user;
    }

    public async Task<List<User>> FindAll()
    {
        return await db.Users.AsQueryable().OrderBy(x => x.Name).AsNoTracking().ToListAsync();
    }

    public async Task<User?> FindById(long id)
    {
        return await db.Users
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
            db.Users.Remove(row);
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
