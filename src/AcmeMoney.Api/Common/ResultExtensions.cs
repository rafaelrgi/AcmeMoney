using AcmeMoney.Domain.Common;

namespace AcmeMoney.Api.Common;

public static class ResultExtensions
{
    public static IResult ToHttpError(this Result result) => result.Error?.Code switch
    {
        ErrorCodes.NotFound => Results.NotFound(new { error = result.Error!.Message }),
        ErrorCodes.Unauthorized => Results.Unauthorized(),
        ErrorCodes.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
        //ErrorCodes.Validation => Results.BadRequest(new { error = result.Error!.Message }),
        _ => Results.BadRequest(new { error = result.Error!.Message })
    };

    public static IResult ToHttpError<T>(this Result<T> result) where T : class => result.Error?.Code switch
    {
        ErrorCodes.NotFound => Results.NotFound(new { error = result.Error!.Message }),
        ErrorCodes.Unauthorized => Results.Unauthorized(),
        ErrorCodes.Forbidden => Results.StatusCode(StatusCodes.Status403Forbidden),
        //ErrorCodes.Validation => Results.BadRequest(new { error = result.Error!.Message }),
        _ => Results.BadRequest(new { error = result.Error!.Message })
    };
}
