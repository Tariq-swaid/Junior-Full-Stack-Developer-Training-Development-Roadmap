using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Clinic.Api.Middleware;
using Microsoft.OpenApi; // OpenAPI.NET v3 types used by .NET 11 OpenApi

namespace Clinic.Api.Extensions;

public static class ApiServiceExtensions
{
    public const string CorsPolicy = "frontend";
    public const string BookingPolicy = "booking";   // POSTs that create or change bookings
    public const string ReadPolicy = "read";         // public GETs
    public const string LoginPolicy = "login";       // brute-force protection

    public static IServiceCollection AddApiLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers().AddJsonOptions(options =>
        {
            // "Pending" instead of 0 in responses (and accepted in requests).
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.JsonSerializerOptions.Converters.Add(new FlexibleTimeOnlyConverter());   // "09:00" and "09:00:00"
        });

        // .NET 11 built-in OpenAPI document generation (/openapi/v1.json)
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "Clinic API",
                    Version = "v1",
                    Description = "Clinic booking and management API"
                };

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste your JWT token (without 'Bearer ' prefix)."
                };

                return Task.CompletedTask;
            });
        });

        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddHealthChecks();

        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        services.AddCors(options => options.AddPolicy(CorsPolicy, policy =>
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

        var bookingPermits = configuration.GetValue("RateLimiting:BookingPermitPerMinute", 10);
        var readPermits = configuration.GetValue("RateLimiting:ReadPermitPerMinute", 120);
        var loginPermits = configuration.GetValue("RateLimiting:LoginPermitPerMinute", 5);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(BookingPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: ClientKey(context),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = bookingPermits,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

            options.AddPolicy(ReadPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: ClientKey(context),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = readPermits,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

            options.AddPolicy(LoginPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: ClientKey(context),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = loginPermits,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

            options.OnRejected = async (context, _) =>
            {
                await Results.Problem(
                    statusCode: StatusCodes.Status429TooManyRequests,
                    title: "Too many requests. Please wait a moment and try again.",
                    extensions: new Dictionary<string, object?> { ["code"] = "RateLimit.Exceeded" })
                    .ExecuteAsync(context.HttpContext);
            };
        });

        return services;
    }

    public static WebApplication UseApiLayer(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();          // 401 / 403 / 404 without a body become problem responses
        app.UseCors(CorsPolicy);
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "Clinic API v1");
                options.RoutePrefix = "swagger"; // /swagger
            });
        }

        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }

    private static string ClientKey(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}