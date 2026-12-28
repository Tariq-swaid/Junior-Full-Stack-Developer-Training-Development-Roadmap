using Clinic.Application.Abstractions;
using Clinic.Infrastructure.BackgroundJobs;
using Clinic.Infrastructure.Identity;
using Clinic.Infrastructure.Persistence;
using Clinic.Infrastructure.Persistence.Procedures;
using Clinic.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Clinic.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing from appsettings.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        // The same scoped AppDbContext instance serves both the interface and the transaction runner,
        // so the runner's transaction covers everything the services save.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<ITransactionRunner, SqlServerTransactionRunner>();

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddSingleton<IClock, SystemClock>();
        services.AddHostedService<ExpirePendingAppointmentsJob>();
        services.AddScoped<IDoctorReportQueryService, ClinicStoredProcedures>();

        return services;
    }
}