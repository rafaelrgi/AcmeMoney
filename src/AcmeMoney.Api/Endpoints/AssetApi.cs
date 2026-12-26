using AcmeMoney.Api.Common;
using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;

namespace AcmeMoney.Api.Endpoints;

public static class AssetApi
{
    const string ApiRoute = "/api/assets";

    public static IEndpointRouteBuilder MapAssetEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut(ApiRoute, Save); //TODO: .RequireAuthorization(); ???
        app.MapGet(ApiRoute, GetAssets); //TODO: .RequireAuthorization(); ???
        app.MapGet($"{ApiRoute}/{{id:long}}", GetAsset); //TODO: .RequireAuthorization(); ???
        app.MapDelete($"{ApiRoute}/{{id:long}}", Delete); //TODO: .RequireAuthorization(); ???
        return app;
    }

    private static async Task<IResult> Delete(long id, IAssetAppService service)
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

    private static async Task<IResult> GetAssets(IAssetAppService service)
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

    private static async Task<IResult> GetAsset(long id, IAssetAppService service)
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

    private static async Task<IResult> Save(AssetRequest request, IAssetAppService service)
    {
        try
        {
            var result = await service.Save(request);
            if (!result.IsSuccess)
                return result.ToHttpError();

            var asset = result.Value!;
            return request.Id == 0
                ? Results.Created($"{ApiRoute}/{asset?.Id}", asset)
                : Results.Ok(asset);
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }
}
