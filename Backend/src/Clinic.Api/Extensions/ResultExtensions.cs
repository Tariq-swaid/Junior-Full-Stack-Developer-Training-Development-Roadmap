using Clinic.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Extensions;

public static class ResultExtensions
{
    /// <summary>
    /// Turns a business error into an HTTP problem response. The stable error code is in the "code" field
    /// so the frontend can show a translated message.
    /// </summary>
    public static ObjectResult ToProblem(this Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails { Status = status, Title = error.Message };
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem) { StatusCode = status };
    }
}

/// <summary>Errors that belong to the HTTP layer itself.</summary>
public static class ApiErrors
{
    public static readonly Error InvalidDateTime = Error.Validation(
        "Request.InvalidDateTime",
        "Send the date and time without a time zone, for example 2027-01-03T10:00:00.");
}