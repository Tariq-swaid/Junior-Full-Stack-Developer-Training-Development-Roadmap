using Clinic.Application.Common;

namespace Clinic.Application.Admin;

public interface ICatalogAdminService
{
    // services
    Task<IReadOnlyList<ServiceAdminDto>> GetServicesAsync(CancellationToken ct = default);
    Task<Result<ServiceAdminDto>> CreateServiceAsync(SaveServiceRequest request, CancellationToken ct = default);
    Task<Result<ServiceAdminDto>> UpdateServiceAsync(int id, SaveServiceRequest request, CancellationToken ct = default);
    Task<Result<ServiceAdminDto>> SetServiceActiveAsync(int id, bool isActive, CancellationToken ct = default);

    // doctors
    Task<IReadOnlyList<DoctorAdminDto>> GetDoctorsAsync(CancellationToken ct = default);
    Task<Result<DoctorAdminDto>> CreateDoctorAsync(CreateDoctorRequest request, CancellationToken ct = default);
    Task<Result<DoctorAdminDto>> UpdateDoctorAsync(int id, UpdateDoctorRequest request, CancellationToken ct = default);
    Task<Result<DoctorAdminDto>> SetDoctorActiveAsync(int id, bool isActive, CancellationToken ct = default);
    Task<Result<DoctorAdminDto>> SetDoctorServicesAsync(int id, IReadOnlyCollection<int> serviceIds, CancellationToken ct = default);

    // weekly hours
    Task<Result<IReadOnlyList<ScheduleDayDto>>> GetScheduleAsync(int doctorId, CancellationToken ct = default);
    Task<Result<ScheduleSaveResult>> SaveScheduleAsync(int doctorId, IReadOnlyList<ScheduleDayDto> days, CancellationToken ct = default);
}