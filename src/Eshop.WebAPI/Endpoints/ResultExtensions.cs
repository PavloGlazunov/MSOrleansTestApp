using Eshop.Core.Results;

namespace Eshop.WebAPI.Endpoints;

internal static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result) => result switch
    {
        Error error => error.ToProblem(),
        Success => TypedResults.NoContent()
    };

    public static IResult ToHttpResult<T>(this Result<T> result) where T : notnull => result switch
    {
        Error error => error.ToProblem(),
        T value => TypedResults.Ok(value)
    };

    public static IResult ToCreatedResult(this Result<Guid> result, string route) => result switch
    {
        Error error => error.ToProblem(),
        Guid id => TypedResults.Created($"{route}/{id}", id)
    };

    private static IResult ToProblem(this Error error) => TypedResults.Problem(
        statusCode: error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        },
        title: error.Code,
        detail: error.Message);
}
