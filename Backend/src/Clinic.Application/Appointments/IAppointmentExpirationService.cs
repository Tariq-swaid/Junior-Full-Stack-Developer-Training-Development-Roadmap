namespace Clinic.Application.Appointments;

public interface IAppointmentExpirationService
{
    Task<int> ExpireStaleAsync(CancellationToken cancellationToken = default);
}