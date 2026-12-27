using Clinic.Application.Common;

namespace Clinic.Application.Settings;

public interface ISettingsService
{
    /// <summary>Reads all settings once and returns them typed. Missing or invalid values fall back to defaults.</summary>
    Task<ClinicConfig> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Validates and saves all settings (admin). Returns the saved values.</summary>
    Task<Result<ClinicConfig>> UpdateAsync(ClinicConfig config, CancellationToken cancellationToken = default);
}