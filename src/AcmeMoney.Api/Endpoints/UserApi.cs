using AcmeMoney.Api.Common;
using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;

namespace AcmeMoney.Api.Endpoints;

public static class UserApi
{
    const string ApiRoute = "/api/users";

    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut(ApiRoute, Save); //TODO: .RequireAuthorization(); ???
        app.MapGet(ApiRoute, GetUsers); //TODO: .RequireAuthorization(); ???
        app.MapGet($"{ApiRoute}/{{id:long}}", GetUser); //TODO: .RequireAuthorization(); ???
        app.MapDelete($"{ApiRoute}/{{id:long}}", Delete); //TODO: .RequireAuthorization(); ???
        return app;
    }

    private static async Task<IResult> Delete(long id, IUserAppService service)
    {
        try
        {
            var result = await service.Delete(id);
            return result.IsSuccess
                ? Results.Ok()
                : result.ToHttpError();
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }

    private static async Task<IResult> GetUsers(IUserAppService service)
    {
        try
        {
            var result = await service.Get();
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.ToHttpError();
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }

    private static async Task<IResult> GetUser(long id, IUserAppService service)
    {
        try
        {
            var result = await service.Get(id);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : result.ToHttpError();
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }

    private static async Task<IResult> Save(UserRequest request, IUserAppService service)
    {
        try
        {
            var result = await service.Save(request);
            if (!result.IsSuccess)
                return result.ToHttpError();

            var user = result.Value!;
            return request.Id == 0
                ? Results.Created($"{ApiRoute}/{user?.Id}", user)
                : Results.Ok(user);
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }
}
