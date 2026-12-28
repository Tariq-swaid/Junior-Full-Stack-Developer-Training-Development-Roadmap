using Clinic.Application.Reports;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Application.Abstractions
{
    public interface IDoctorReportQueryService
    {
        Task<List<DoctorPatientReportDto>> GetDoctorPatientReportAsync(
            DateOnly fromDate,
            DateOnly toDate,
            int? doctorId = null,
            CancellationToken cancellationToken = default);
    }
}
