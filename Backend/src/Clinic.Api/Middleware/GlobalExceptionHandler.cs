using Microsoft.AspNetCore.Diagnostics;

namespace Clinic.Api.Middleware;

/// <summary>Anything not handled as a business error becomes a safe 500 (details only in the log).</summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Something went wrong. Please try again.",
            extensions: new Dictionary<string, object?> { ["code"] = "Server.Error" })
            .ExecuteAsync(httpContext);

        return true;
    }
}