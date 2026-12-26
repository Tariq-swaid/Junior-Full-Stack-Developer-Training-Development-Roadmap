using Clinic.Application.Abstractions;
using Clinic.Domain.Entities;

namespace Clinic.Application.Appointments;

internal static class AppointmentLocks
{
    public static string Key(int doctorId, DateOnly date) => $"clinic:doctor:{doctorId}:{date:yyyyMMdd}";
}

internal static class AppointmentHistory
{
    public static void Add(IAppDbContext db, Appointment appointment, byte? from, byte to, int? userId, DateTime now, string? note)
    {
        db.AppointmentStatusHistories.Add(new AppointmentStatusHistory
        {
            Appointment = appointment,
            FromStatus = from,
            ToStatus = to,
            ChangedByUserId = userId,
            ChangedAt = now,
            Note = note is { Length: > 200 } ? note[..200] : note
        });
    }
}