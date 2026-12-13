using AcmeMoney.Domain.Entities;

namespace AcmeMoney.Application.Dtos;

public sealed record UserRequest
(
    long Id, string Name, string Email, string Password
);

public sealed record UserResponse(long Id, string Name, string Email)
{
    public static UserResponse FromEntity(User user) => new(user.Id, user.Name, user.Email);
}
