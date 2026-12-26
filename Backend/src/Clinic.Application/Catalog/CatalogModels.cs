namespace Clinic.Application.Catalog;

public sealed record ServiceDto(int Id, string Name, int DurationMinutes, decimal Price);

public sealed record DoctorDto(int Id, string Name, string Specialty, string? Bio, IReadOnlyList<int> ServiceIds);