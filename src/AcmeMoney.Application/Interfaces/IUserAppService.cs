using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Application.Interfaces;

public interface IUserAppService
{
    Task<Result<UserResponse>> SaveUser(UserRequest request);
    Task<Result<UserResponse[]>> GetUsers();
}
