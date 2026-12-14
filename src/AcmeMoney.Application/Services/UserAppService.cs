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

    public async Task<Result<UserResponse>> SaveUser(UserRequest request)
    {
        if (!User.IsValidPassword(request.Password))
            return Result<UserResponse>.Fail("Invalid password");
        var password = AuthService.HashPassword(request.Password);
        // Fail-safe against unhashed/empty password before persistence
        if (string.IsNullOrEmpty(password) || password == request.Password)
            return Result<UserResponse>.Fail("Could not validate the password");

        var result = User.Create(
            request.Id,
            request.Name,
            request.Email,
            password
        );
        if (!result.IsSuccess)
            return Result<UserResponse>.Fail(result.ErrorMessage!);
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

    public async Task<Result<UserResponse[]>> GetUsers()
    {
        var rows = await _repository.FindAll();
        var response = rows.Select(UserResponse.FromEntity).ToArray();
        return Result<UserResponse[]>.Ok(response);
    }

    private static bool IsInserting(User user)
    {
       return user.Id == 0;
    }
}
