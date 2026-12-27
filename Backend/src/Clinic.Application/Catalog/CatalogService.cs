using Clinic.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Catalog;

public sealed class CatalogService(IAppDbContext db) : ICatalogService
{
    public async Task<IReadOnlyList<ServiceDto>> GetServicesAsync(CancellationToken cancellationToken = default)
    {
        return await db.Services.AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new ServiceDto(s.Id, s.Name, s.DurationMinutes, s.Price))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DoctorDto>> GetDoctorsAsync(int? serviceId, CancellationToken cancellationToken = default)
    {
        var query = db.Doctors.AsNoTracking().Where(d => d.IsActive);

        if (serviceId is int id)
            query = query.Where(d => d.Services.Any(s => s.Id == id && s.IsActive));

        var rows = await query
            .OrderBy(d => d.User.FullName)
            .Select(d => new
            {
                d.Id,
                Name = d.User.FullName,
                d.Specialty,
                d.Bio,
                ServiceIds = d.Services.Where(s => s.IsActive).Select(s => s.Id).ToList()
            })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new DoctorDto(r.Id, r.Name, r.Specialty, r.Bio, r.ServiceIds)).ToList();
    }
}