using AcmeMoney.Api.Common;
using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;

namespace AcmeMoney.Api.Endpoints;

public static class PortfolioApi
{
    const string ApiRoute = "/api/portfolios";

    public static IEndpointRouteBuilder MapPortfolioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPut(ApiRoute, Save); //TODO: .RequireAuthorization(); ???
        app.MapGet(ApiRoute, GetPortfolios); //TODO: .RequireAuthorization(); ???
        app.MapGet($"{ApiRoute}/{{id:long}}", GetPortfolio); //TODO: .RequireAuthorization(); ???
        app.MapDelete($"{ApiRoute}/{{id:long}}", Delete); //TODO: .RequireAuthorization(); ???
        return app;
    }

    private static async Task<IResult> Delete(long id, IPortfolioAppService service)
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

    private static async Task<IResult> GetPortfolios(IPortfolioAppService service)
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

    private static async Task<IResult> GetPortfolio(long id, IPortfolioAppService service)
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

    private static async Task<IResult> Save(PortfolioRequest request, IPortfolioAppService service)
    {
        try
        {
            var result = await service.Save(request);
            if (!result.IsSuccess)
                return result.ToHttpError();

            var dto = result.Value!;
            return request.Id == 0
                ? Results.Created($"{ApiRoute}/{dto?.Id}", dto)
                : Results.Ok(dto);
        }
        catch (Exception e)
        {
            return Results.InternalServerError();
        }
    }
}
