using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Appointment> Appointments { get; }
    DbSet<AppointmentStatusHistory> AppointmentStatusHistories { get; }
    DbSet<ClinicSetting> ClinicSettings { get; }
    DbSet<Doctor> Doctors { get; }
    DbSet<DoctorSchedule> DoctorSchedules { get; }
    DbSet<DoctorTimeOff> DoctorTimeOffs { get; }
    DbSet<Patient> Patients { get; }
    DbSet<Role> Roles { get; }
    DbSet<Service> Services { get; }
    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}