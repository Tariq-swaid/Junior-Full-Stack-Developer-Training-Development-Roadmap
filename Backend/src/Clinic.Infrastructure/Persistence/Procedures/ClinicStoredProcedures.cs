using Clinic.Application.Abstractions;
using Clinic.Application.Reports;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Clinic.Infrastructure.Persistence.Procedures;

public sealed class ClinicStoredProcedures : IDoctorReportQueryService
{
    private readonly AppDbContext _dbContext;

    public ClinicStoredProcedures(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<DoctorPatientReportDto>> GetDoctorPatientReportAsync(
        DateOnly fromDate,
        DateOnly toDate,
        int? doctorId = null,
        CancellationToken cancellationToken = default)
    {
        var fromParam = new SqlParameter("@FromDate", SqlDbType.Date)
        {
            Value = fromDate.ToDateTime(TimeOnly.MinValue)
        };

        var toParam = new SqlParameter("@ToDate", SqlDbType.Date)
        {
            Value = toDate.ToDateTime(TimeOnly.MinValue)
        };

        var doctorParam = new SqlParameter("@DoctorId", SqlDbType.Int)
        {
            Value = (object?)doctorId ?? DBNull.Value
        };

        return await _dbContext.Database
            .SqlQueryRaw<DoctorPatientReportDto>(
                "EXEC dbo.sp_DoctorPatientReport @FromDate = @FromDate, @ToDate = @ToDate, @DoctorId = @DoctorId",
                fromParam,
                toParam,
                doctorParam)
            .ToListAsync(cancellationToken);
    }
}