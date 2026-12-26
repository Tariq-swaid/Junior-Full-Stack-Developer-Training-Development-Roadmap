namespace Clinic.Application.Catalog;

/// <summary>Read-only lists shown on the booking page.</summary>
public interface ICatalogService
{
    Task<IReadOnlyList<ServiceDto>> GetServicesAsync(CancellationToken cancellationToken = default);

    /// <summary>Active doctors. When serviceId is given, only doctors who provide that service.</summary>
    Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync(int? serviceId, CancellationToken cancellationToken = default);
}