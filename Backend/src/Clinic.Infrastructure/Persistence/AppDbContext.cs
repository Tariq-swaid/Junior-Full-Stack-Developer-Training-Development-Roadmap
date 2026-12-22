using System;
using System.Collections.Generic;
using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentStatusHistory> AppointmentStatusHistories { get; set; }

    public virtual DbSet<ClinicSetting> ClinicSettings { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorSchedule> DoctorSchedules { get; set; }

    public virtual DbSet<DoctorTimeOff> DoctorTimeOffs { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasIndex(e => new { e.DoctorId, e.StartDateTime }, "IX_Appointments_Doctor_Start");

            entity.HasIndex(e => e.PatientId, "IX_Appointments_Patient");

            entity.HasIndex(e => e.ExpiresAt, "IX_Appointments_Pending_Expiry").HasFilter("([Status]=(0))");

            entity.HasIndex(e => e.ShortCode, "UQ_Appointments_ShortCode").IsUnique();

            entity.HasIndex(e => e.PublicToken, "UQ_Appointments_Token").IsUnique();

            entity.HasIndex(e => new { e.DoctorId, e.StartDateTime }, "UX_Appointments_Doctor_Start_Active")
                .IsUnique()
                .HasFilter("([Status]<=(2))");

            entity.Property(e => e.CancelledReason).HasMaxLength(200);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Appointments_CreatedAt");
            entity.Property(e => e.EndDateTime).HasPrecision(0);
            entity.Property(e => e.ExpiresAt).HasPrecision(0);
            entity.Property(e => e.PatientNote).HasMaxLength(300);
            entity.Property(e => e.PublicToken).HasDefaultValueSql("(newid())", "DF_Appointments_Token");
            entity.Property(e => e.ShortCode).HasMaxLength(8);
            entity.Property(e => e.StartDateTime).HasPrecision(0);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.VisitNotes).HasMaxLength(1000);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_Appointments_Users");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Doctors");

            entity.HasOne(d => d.Patient).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Patients");

            entity.HasOne(d => d.Service).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointments_Services");
        });

        modelBuilder.Entity<AppointmentStatusHistory>(entity =>
        {
            entity.ToTable("AppointmentStatusHistory");

            entity.HasIndex(e => e.AppointmentId, "IX_ApptHistory_Appointment");

            entity.Property(e => e.ChangedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_ApptHistory_ChangedAt");
            entity.Property(e => e.Note).HasMaxLength(200);

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentStatusHistories)
                .HasForeignKey(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApptHistory_Appointments");

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.AppointmentStatusHistories)
                .HasForeignKey(d => d.ChangedByUserId)
                .HasConstraintName("FK_ApptHistory_Users");
        });

        modelBuilder.Entity<ClinicSetting>(entity =>
        {
            entity.HasKey(e => e.SettingKey);

            entity.Property(e => e.SettingKey).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.SettingValue).HasMaxLength(200);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Doctors_UserId").IsUnique();

            entity.Property(e => e.Bio).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Doctors_IsActive");
            entity.Property(e => e.Specialty).HasMaxLength(100);

            entity.HasOne(d => d.User).WithOne(p => p.Doctor)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doctors_Users");

            entity.HasMany(d => d.Services).WithMany(p => p.Doctors)
                .UsingEntity<Dictionary<string, object>>(
                    "DoctorService",
                    r => r.HasOne<Service>().WithMany()
                        .HasForeignKey("ServiceId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DoctorServices_Services"),
                    l => l.HasOne<Doctor>().WithMany()
                        .HasForeignKey("DoctorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DoctorServices_Doctors"),
                    j =>
                    {
                        j.HasKey("DoctorId", "ServiceId");
                        j.ToTable("DoctorServices");
                        j.IndexerProperty<int>("DoctorId");
                        j.IndexerProperty<int>("ServiceId");
                    });
        });

        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            entity.HasIndex(e => new { e.DoctorId, e.DayOfWeek }, "UQ_DoctorSchedules_DoctorDay").IsUnique();

            entity.Property(e => e.BreakEnd).HasPrecision(0);
            entity.Property(e => e.BreakStart).HasPrecision(0);
            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.StartTime).HasPrecision(0);

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorSchedules)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DoctorSchedules_Doctors");
        });

        modelBuilder.Entity<DoctorTimeOff>(entity =>
        {
            entity.ToTable("DoctorTimeOff");

            entity.HasIndex(e => new { e.DoctorId, e.StartDateTime, e.EndDateTime }, "IX_DoctorTimeOff_Doctor_Range");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_DoctorTimeOff_CreatedAt");
            entity.Property(e => e.EndDateTime).HasPrecision(0);
            entity.Property(e => e.Reason).HasMaxLength(200);
            entity.Property(e => e.StartDateTime).HasPrecision(0);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.DoctorTimeOffs)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DoctorTimeOff_Users");

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorTimeOffs)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK_DoctorTimeOff_Doctors");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(e => e.Phone, "UQ_Patients_Phone").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Patients_CreatedAt");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Roles_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Services_Name").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Services_IsActive");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Users_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Users_IsActive");
            entity.Property(e => e.PasswordHash).HasMaxLength(255);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
