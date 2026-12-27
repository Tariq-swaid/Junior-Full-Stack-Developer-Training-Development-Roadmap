using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities;

public partial class DoctorTimeOff
{
    public int Id { get; set; }

    public int? DoctorId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string? Reason { get; set; }

    public int CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual Doctor? Doctor { get; set; }
}
