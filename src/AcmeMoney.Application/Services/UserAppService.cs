using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;

namespace AcmeMoney.Application.Services;

public class UserAppService : IUserAppService
{
    private readonly IUserRepository _repository;

    public UserAppService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<UserResponse>> Save(UserRequest request)
    {
        var password = request.Password;
        if (!string.IsNullOrEmpty(password))
        {
            if (!User.IsValidPassword(request.Password))
                return Result<UserResponse>.Fail("Invalid password");
            password = AuthService.HashPassword(request.Password);
            // Fail-safe against unhashed/empty password before persistence
            if (string.IsNullOrEmpty(password) || password == request.Password)
                return Result<UserResponse>.Fail("Could not validate the password");
        }

        var result = User.Create(
            request.Id,
            request.Name,
            request.Email,
            password
        );
        if (!result.IsSuccess)
            return Result<UserResponse>.Fail(result.Error!.Message, result.Error!.Code);
        var user = result.Value!;

        if (IsInserting(user))
        {
            var row = await _repository.FindByEmail(user.Email);
            if (row is not null)
                return Result<UserResponse>.Fail("User already exists");
        }

        try
        {
            var row = await _repository.Save(user);
            return Result<UserResponse>.Ok(UserResponse.FromEntity(user));
        }
        catch (Exception e)
        {
            Console.WriteLine($"Save user: {e.Message}");
            return Result<UserResponse>.Fail("Failed to save user");
        }
    }

    public async Task<Result<UserResponse[]>> Get()
    {
        var rows = await _repository.FindAll();
        var response = rows.Select(UserResponse.FromEntity).ToArray();
        return Result<UserResponse[]>.Ok(response);
    }

    public async Task<Result<UserResponse>> Get(long id)
    {
        if (id <= 0)
            return Result<UserResponse>.Fail(ErrorCodes.Validation);
        var row = await _repository.FindById(id);
        if (row is null)
            return Result<UserResponse>.Fail(ErrorCodes.NotFound);

        var response = UserResponse.FromEntity(row);
        return Result<UserResponse>.Ok(response);
    }

    public async Task<Result> Delete(long id)
    {
        if (id <= 0)
            return Result.Fail(ErrorCodes.Validation);
        var result = await _repository.Delete(id);
        return result;
    }

    private static bool IsInserting(User user)
    {
        return user.Id == 0;
    }
}
