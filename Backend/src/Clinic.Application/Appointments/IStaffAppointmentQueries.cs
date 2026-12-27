using Clinic.Application.Common;

namespace Clinic.Application.Appointments;

/// <summary>Read side for the staff screens. A doctor is always limited to their own appointments.</summary>
public interface IStaffAppointmentQueries
{
    /// <summary>All appointments of a day, ordered by time. doctorId filters reception/admin; doctors see only their own.</summary>
    Task<Result<IReadOnlyList<StaffAppointmentItem>>> GetDayAsync(
        StaffActor actor, DateOnly date, int? doctorId, CancellationToken cancellationToken = default);

    /// <summary>Find by booking code, phone (any format, or the last digits) or name. Reception and admin only.</summary>
    Task<Result<IReadOnlyList<StaffAppointmentItem>>> SearchAsync(
        StaffActor actor, string term, CancellationToken cancellationToken = default);

    /// <summary>Upcoming appointments hit by a leave or closure that must be moved. Reception and admin only.</summary>
    Task<Result<IReadOnlyList<StaffAppointmentItem>>> GetNeedsRescheduleAsync(
        StaffActor actor, CancellationToken cancellationToken = default);

    /// <summary>Completed visits of one patient with the doctor's notes. Doctors see their own visits, admin all.</summary>
    Task<Result<IReadOnlyList<PatientVisitItem>>> GetPatientVisitsAsync(
        StaffActor actor, int patientId, CancellationToken cancellationToken = default);
}