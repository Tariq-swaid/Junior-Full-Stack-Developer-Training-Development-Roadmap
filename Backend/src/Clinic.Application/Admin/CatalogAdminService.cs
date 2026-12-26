using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Admin;

public sealed class CatalogAdminService(
    IAppDbContext db,
    IPasswordHasher hasher,
    IClock clock,
    ITransactionRunner transactions,
    IRescheduleFlagService rescheduleFlags) : ICatalogAdminService
{
    // Admin changes that can affect existing appointments run one at a time.
    internal const string AdminLockKey = "clinic:admin";

    // ------------------------------------------------------------------ services

    public async Task<IReadOnlyList<ServiceAdminDto>> GetServicesAsync(CancellationToken ct = default) =>
        await db.Services.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new ServiceAdminDto(s.Id, s.Name, s.DurationMinutes, s.Price, s.IsActive))
            .ToListAsync(ct);

    public async Task<Result<ServiceAdminDto>> CreateServiceAsync(SaveServiceRequest request, CancellationToken ct = default)
    {
        var invalid = ValidateService(request, out var name);
        if (invalid is not null) return invalid;

        var lower = name.ToLowerInvariant();
        if (await db.Services.AsNoTracking().AnyAsync(s => s.Name.ToLower() == lower, ct))
            return Errors.Admin.ServiceNameTaken;

        var service = new Service { Name = name, DurationMinutes = request.DurationMinutes, Price = request.Price, IsActive = true };
        db.Services.Add(service);
        await db.SaveChangesAsync(ct);

        return ToDto(service);
    }

    public async Task<Result<ServiceAdminDto>> UpdateServiceAsync(int id, SaveServiceRequest request, CancellationToken ct = default)
    {
        var invalid = ValidateService(request, out var name);
        if (invalid is not null) return invalid;

        var service = await db.Services.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (service is null) return Errors.Service.NotFound;

        var lower = name.ToLowerInvariant();
        if (await db.Services.AsNoTracking().AnyAsync(s => s.Id != id && s.Name.ToLower() == lower, ct))
            return Errors.Admin.ServiceNameTaken;

        // Existing appointments keep the end time they were booked with.
        service.Name = name;
        service.DurationMinutes = request.DurationMinutes;
        service.Price = request.Price;
        await db.SaveChangesAsync(ct);

        return ToDto(service);
    }

    public async Task<Result<ServiceAdminDto>> SetServiceActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var service = await db.Services.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (service is null) return Errors.Service.NotFound;

        service.IsActive = isActive;   // an inactive service is only hidden from new bookings
        await db.SaveChangesAsync(ct);

        return ToDto(service);
    }

    private static Error? ValidateService(SaveServiceRequest r, out string name)
    {
        name = (r.Name ?? string.Empty).Trim();
        if (name.Length is < 2 or > 100)
            return Error.Validation("Service.InvalidName", "Service name must be 2 to 100 characters.");
        if (r.DurationMinutes is < 5 or > 480)
            return Error.Validation("Service.InvalidDuration", "Duration must be between 5 and 480 minutes.");
        if (r.Price < 0 || r.Price > 10000 || decimal.Round(r.Price, 2) != r.Price)
            return Error.Validation("Service.InvalidPrice", "Price must be between 0 and 10000 with at most 2 decimals.");
        return null;
    }

    private static ServiceAdminDto ToDto(Service s) => new(s.Id, s.Name, s.DurationMinutes, s.Price, s.IsActive);

    // ------------------------------------------------------------------ doctors

    public async Task<IReadOnlyList<DoctorAdminDto>> GetDoctorsAsync(CancellationToken ct = default)
    {
        var rows = await db.Doctors.AsNoTracking()
            .OrderBy(d => d.User.FullName)
            .Select(d => new
            {
                d.Id,
                d.UserId,
                d.User.FullName,
                d.User.Email,
                d.Specialty,
                d.Bio,
                d.IsActive,
                ServiceIds = d.Services.Select(s => s.Id).ToList()
            })
            .ToListAsync(ct);

        return rows.Select(r => new DoctorAdminDto(r.Id, r.UserId, r.FullName, r.Email, r.Specialty, r.Bio, r.IsActive, r.ServiceIds)).ToList();
    }

    public async Task<Result<DoctorAdminDto>> CreateDoctorAsync(CreateDoctorRequest request, CancellationToken ct = default)
    {
        var email = AccountRules.NormalizeEmail(request.Email);
        var invalid = AccountRules.Validate(request.FullName, email, request.Password)
                      ?? ValidateDoctorProfile(request.Specialty, request.Bio);
        if (invalid is not null) return invalid;

        if (await db.Users.AsNoTracking().AnyAsync(u => u.Email.ToLower() == email, ct))
            return Errors.Admin.EmailTaken;

        var wanted = request.ServiceIds?.Distinct().ToList() ?? new List<int>();
        var services = await db.Services.Where(s => wanted.Contains(s.Id)).ToListAsync(ct);
        if (services.Count != wanted.Count) return Errors.Service.NotFound;

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = hasher.Hash(request.Password),
            RoleId = (byte)RoleType.Doctor,
            IsActive = true,
            CreatedAt = clock.Now
        };
        var doctor = new Doctor
        {
            User = user,
            Specialty = request.Specialty.Trim(),
            Bio = string.IsNullOrWhiteSpace(request.Bio) ? null : request.Bio.Trim(),
            IsActive = true
        };
        foreach (var s in services) doctor.Services.Add(s);

        db.Users.Add(user);
        db.Doctors.Add(doctor);
        await db.SaveChangesAsync(ct);   // user + doctor are saved together

        return await LoadDoctorAsync(doctor.Id, ct);
    }

    public async Task<Result<DoctorAdminDto>> UpdateDoctorAsync(int id, UpdateDoctorRequest request, CancellationToken ct = default)
    {
        var name = (request.FullName ?? string.Empty).Trim();
        if (name.Length is < 2 or > 100)
            return Error.Validation("User.InvalidName", "Full name must be 2 to 100 characters.");
        var invalid = ValidateDoctorProfile(request.Specialty, request.Bio);
        if (invalid is not null) return invalid;

        var doctor = await db.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doctor is null) return Errors.Doctor.NotFound;

        doctor.User.FullName = name;
        doctor.Specialty = request.Specialty.Trim();
        doctor.Bio = string.IsNullOrWhiteSpace(request.Bio) ? null : request.Bio.Trim();
        await db.SaveChangesAsync(ct);

        return await LoadDoctorAsync(id, ct);
    }

    public async Task<Result<DoctorAdminDto>> SetDoctorActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var doctor = await db.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doctor is null) return Errors.Doctor.NotFound;

        await transactions.RunAsync(AdminLockKey, async token =>
        {
            doctor.IsActive = isActive;
            doctor.User.IsActive = isActive;      // a disabled doctor cannot log in either
            await db.SaveChangesAsync(token);

            // Disabling: every upcoming appointment must be moved. Enabling: clears flags that no longer apply.
            await rescheduleFlags.RecomputeAsync(new[] { id }, token);
            return true;
        }, ct);

        return await LoadDoctorAsync(id, ct);
    }

    public async Task<Result<DoctorAdminDto>> SetDoctorServicesAsync(int id, IReadOnlyCollection<int> serviceIds, CancellationToken ct = default)
    {
        var doctor = await db.Doctors.Include(d => d.Services).FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doctor is null) return Errors.Doctor.NotFound;

        var wanted = serviceIds?.Distinct().ToList() ?? new List<int>();
        var services = await db.Services.Where(s => wanted.Contains(s.Id)).ToListAsync(ct);
        if (services.Count != wanted.Count) return Errors.Service.NotFound;

        // Change only the differences (remove / add), never remove-and-re-add the same link.
        foreach (var gone in doctor.Services.Where(s => !wanted.Contains(s.Id)).ToList())
            doctor.Services.Remove(gone);
        foreach (var added in services.Where(s => doctor.Services.All(x => x.Id != s.Id)).ToList())
            doctor.Services.Add(added);

        await db.SaveChangesAsync(ct);
        return await LoadDoctorAsync(id, ct);
    }

    private static Error? ValidateDoctorProfile(string? specialty, string? bio)
    {
        if (string.IsNullOrWhiteSpace(specialty) || specialty.Trim().Length > 100)
            return Error.Validation("Doctor.InvalidSpecialty", "Specialty is required (up to 100 characters).");
        if (bio is { Length: > 500 })
            return Error.Validation("Doctor.InvalidBio", "Bio can be up to 500 characters.");
        return null;
    }

    private async Task<Result<DoctorAdminDto>> LoadDoctorAsync(int id, CancellationToken ct)
    {
        var row = await db.Doctors.AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new
            {
                d.Id,
                d.UserId,
                d.User.FullName,
                d.User.Email,
                d.Specialty,
                d.Bio,
                d.IsActive,
                ServiceIds = d.Services.Select(s => s.Id).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (row is null) return Errors.Doctor.NotFound;
        return new DoctorAdminDto(row.Id, row.UserId, row.FullName, row.Email, row.Specialty, row.Bio, row.IsActive, row.ServiceIds);
    }

    // ------------------------------------------------------------------ weekly hours

    public async Task<Result<IReadOnlyList<ScheduleDayDto>>> GetScheduleAsync(int doctorId, CancellationToken ct = default)
    {
        if (!await db.Doctors.AsNoTracking().AnyAsync(d => d.Id == doctorId, ct)) return Errors.Doctor.NotFound;

        var rows = await db.DoctorSchedules.AsNoTracking()
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.DayOfWeek)
            .ToListAsync(ct);

        IReadOnlyList<ScheduleDayDto> days = rows.Select(ToDto).ToList();
        return Result.Success(days);
    }

    public async Task<Result<ScheduleSaveResult>> SaveScheduleAsync(int doctorId, IReadOnlyList<ScheduleDayDto> days, CancellationToken ct = default)
    {
        var problem = ScheduleValidator.Validate(days);
        if (problem is not null) return Error.Validation("Schedule.Invalid", problem);

        if (!await db.Doctors.AsNoTracking().AnyAsync(d => d.Id == doctorId, ct)) return Errors.Doctor.NotFound;

        return await transactions.RunAsync<Result<ScheduleSaveResult>>(AdminLockKey, async token =>
        {
            var existing = await db.DoctorSchedules.Where(s => s.DoctorId == doctorId).ToListAsync(token);

            // Update in place, add the new days, remove the missing ones (never delete + insert the same
            // weekday in one save: the unique index on doctor + weekday would complain).
            foreach (var day in days)
            {
                var row = existing.FirstOrDefault(s => s.DayOfWeek == (byte)day.DayOfWeek);
                if (row is null)
                {
                    row = new DoctorSchedule { DoctorId = doctorId, DayOfWeek = (byte)day.DayOfWeek };
                    db.DoctorSchedules.Add(row);
                }
                row.StartTime = Whole(day.Start);
                row.EndTime = Whole(day.End);
                row.BreakStart = day.BreakStart is { } bs ? Whole(bs) : null;
                row.BreakEnd = day.BreakEnd is { } be ? Whole(be) : null;
            }
            foreach (var gone in existing.Where(s => days.All(d => (byte)d.DayOfWeek != s.DayOfWeek)).ToList())
                db.DoctorSchedules.Remove(gone);

            await db.SaveChangesAsync(token);

            var flagged = await rescheduleFlags.RecomputeAsync(new[] { doctorId }, token);

            IReadOnlyList<ScheduleDayDto> saved = days.OrderBy(d => d.DayOfWeek).ToList();
            return new ScheduleSaveResult(saved, flagged.Count);
        }, ct);
    }

    private static ScheduleDayDto ToDto(DoctorSchedule s) =>
        new(s.DayOfWeek, s.StartTime, s.EndTime, s.BreakStart, s.BreakEnd);

    private static TimeOnly Whole(TimeOnly t) => new(t.Hour, t.Minute, t.Second);   // the database column is TIME(0)
}