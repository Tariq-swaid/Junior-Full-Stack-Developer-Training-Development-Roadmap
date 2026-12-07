using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OrderFulfillment.Api.Exceptions;

namespace OrderFulfillment.Api.Middleware;

public class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException => (
                HttpStatusCode.NotFound,
                "Resource Not Found",
                exception.Message),

            BadRequestException or ArgumentException => (
                HttpStatusCode.BadRequest,
                "Bad Request",
                exception.Message),

            ConflictException or DbUpdateException => (
                HttpStatusCode.Conflict,
                "Conflict",
                exception is DbUpdateException
                    ? "A database conflict occurred (such as duplicate data or foreign key constraint)."
                    : exception.Message),

            _ => (
                HttpStatusCode.InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred while processing your request.")
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new
        {
            status = (int)statusCode,
            title,
            detail,
            traceId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(payload);
        return context.Response.WriteAsync(json);
    }
}