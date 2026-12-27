using Clinic.Application.Appointments;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Clinic.Infrastructure.BackgroundJobs;

/// <summary>
/// Runs at startup and then every minute (Jobs:ExpirePendingIntervalSeconds): expires unconfirmed bookings
/// so their time goes back on sale. Even if this job is not running, bookings stay correct: an expired
/// Pending never blocks a slot and is cleaned up when someone books that doctor-day.
/// </summary>
public sealed class ExpirePendingAppointmentsJob(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<ExpirePendingAppointmentsJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var seconds = Math.Max(1, configuration.GetValue("Jobs:ExpirePendingIntervalSeconds", 60));
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(seconds));

        do
        {
            try
            {
                using var scope = scopeFactory.CreateScope();   // a fresh DbContext for every run
                var service = scope.ServiceProvider.GetRequiredService<IAppointmentExpirationService>();

                var expired = await service.ExpireStaleAsync(stoppingToken);
                if (expired > 0)
                    logger.LogInformation("Expired {Count} unconfirmed appointment(s).", expired);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // shutting down
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Expiring unconfirmed appointments failed. Will retry on the next tick.");
            }
        }
        while (await WaitForNextTickAsync(timer, stoppingToken));
    }

    private static async Task<bool> WaitForNextTickAsync(PeriodicTimer timer, CancellationToken cancellationToken)
    {
        try { return await timer.WaitForNextTickAsync(cancellationToken); }
        catch (OperationCanceledException) { return false; }
    }
}