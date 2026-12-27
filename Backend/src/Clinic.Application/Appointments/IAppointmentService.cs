using Clinic.Application.Common;
using Clinic.Domain.Enums;

namespace Clinic.Application.Appointments;

public interface IAppointmentService
{

    Task<Result<AppointmentView>> BookAsync(BookAppointmentRequest request, int? staffUserId, CancellationToken cancellationToken = default);

    Task<Result<AppointmentView>> GetByTokenAsync(Guid publicToken, CancellationToken cancellationToken = default);

    Task<Result<AppointmentView>> CancelByTokenAsync(Guid publicToken, CancellationToken cancellationToken = default);


    Task<Result<AppointmentView>> ChangeStatusAsync(
        int appointmentId, AppointmentStatus target, StaffActor actor, string? note, CancellationToken cancellationToken = default);
}