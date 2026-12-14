using AcmeMoney.Domain.Entities;

namespace AcmeMoney.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> FindByEmail(string email);
    Task<User> Save(User userValue);
    Task<List<User>> FindAll();
}
