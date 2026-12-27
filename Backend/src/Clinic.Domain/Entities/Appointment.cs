using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities;

public partial class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public int ServiceId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public byte Status { get; set; }

    public string ShortCode { get; set; } = null!;

    public Guid PublicToken { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public byte Source { get; set; }

    public bool NeedsReschedule { get; set; }

    public string? PatientNote { get; set; }

    public string? VisitNotes { get; set; }

    public string? CancelledReason { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AppointmentStatusHistory> AppointmentStatusHistories { get; set; } = new List<AppointmentStatusHistory>();

    public virtual User? CreatedByUser { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
