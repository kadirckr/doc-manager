using ErrorOr;

namespace Docs.Api.Common;

/// <summary>
/// Maps an <see cref="ErrorOr{T}"/> to an HTTP result, so endpoints can stay one-liners.
/// </summary>
public static class ErrorOrResults
{
    /// <summary>Returns 200 with the value on success, or a problem response derived from the errors.</summary>
    public static IResult ToApiResult<T>(this ErrorOr<T> result) =>
        result.Match(value => Results.Ok(value), ToProblem);

    private static IResult ToProblem(List<Error> errors)
    {
        if (errors.Count == 0)
        {
            return Results.Problem();
        }

        // All validation errors → 400 with a code → messages dictionary.
        if (errors.TrueForAll(e => e.Type == ErrorType.Validation))
        {
            Dictionary<string, string[]> failures = errors
                .GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

            return Results.ValidationProblem(failures);
        }

        // The handlers currently produce only Validation (handled above) and Failure errors.
        Error first = errors[0];
        int status = first.Type == ErrorType.Validation
            ? StatusCodes.Status400BadRequest
            : StatusCodes.Status500InternalServerError;

        return Results.Problem(detail: first.Description, statusCode: status, title: first.Code);
    }
}
