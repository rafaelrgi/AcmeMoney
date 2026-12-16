using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Application.Interfaces;

public interface IUserAppService
{
    Task<Result<UserResponse>> Save(UserRequest request);
    Task<Result<UserResponse[]>> Get();
    Task<Result<UserResponse>> Get(long id);
    Task<Result> Delete(long id);
}
