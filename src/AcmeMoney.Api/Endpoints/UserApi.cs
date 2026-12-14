using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;

namespace AcmeMoney.Api.Endpoints;

public static class UserApi
{
    const string ApiRoute = "/api/users";

    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut(ApiRoute, SaveUser); //TODO: .RequireAuthorization(); ???
        app.MapGet(ApiRoute, GetUsers); //TODO: .RequireAuthorization(); ???
        return app;
    }

    private static async Task<IResult> GetUsers(IUserAppService service)
    {
        try
        {
            var result = await service.GetUsers();
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest($"Error: {result.ErrorMessage}");
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }

    private static async Task<IResult> SaveUser(UserRequest request, IUserAppService service)
    {
        try
        {
            var result = await service.SaveUser(request);
            if (!result.IsSuccess)
                return Results.BadRequest($"Error: {result.ErrorMessage}");

            return request.Id == 0
                ? Results.Created("Created", result.Value)
                : Results.Ok();
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }
}
