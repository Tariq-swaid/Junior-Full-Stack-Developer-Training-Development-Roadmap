using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities;

public partial class Doctor
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Specialty { get; set; } = null!;

    public string? Bio { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    public virtual ICollection<DoctorTimeOff> DoctorTimeOffs { get; set; } = new List<DoctorTimeOff>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
