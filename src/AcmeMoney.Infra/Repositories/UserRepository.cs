using AcmeMoney.Application.Dtos;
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
            db.Users.Update(user);
        else
            await db.Users.AddAsync(user);

        await db.SaveChangesAsync();
        return user;
    }

    public async Task<List<User>> FindAll()
    {
        return await db.Users.AsQueryable().AsNoTracking().ToListAsync();
    }
}
