using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities;

public partial class AppointmentStatusHistory
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }

    public byte? FromStatus { get; set; }

    public byte ToStatus { get; set; }

    public int? ChangedByUserId { get; set; }

    public DateTime ChangedAt { get; set; }

    public string? Note { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual User? ChangedByUser { get; set; }
}
