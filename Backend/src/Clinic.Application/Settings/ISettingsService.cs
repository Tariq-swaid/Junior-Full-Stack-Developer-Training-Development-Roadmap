namespace Clinic.Application.Settings;

public interface ISettingsService
{
    Task<ClinicConfig> GetAsync(CancellationToken cancellationToken = default);
}