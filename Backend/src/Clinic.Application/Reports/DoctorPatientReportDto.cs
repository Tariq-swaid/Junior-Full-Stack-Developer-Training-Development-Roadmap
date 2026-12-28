using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Application.Reports
{
    public sealed class DoctorPatientReportDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int TotalAppointments { get; set; }
        public int SeenAppointments { get; set; }
        public int UniquePatientsSeen { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
        public int NoShowCount { get; set; }
    }
}
