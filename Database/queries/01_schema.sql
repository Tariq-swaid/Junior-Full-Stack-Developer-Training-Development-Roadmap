/* =====================================================================
   Dental Clinic Booking System - 01_schema.sql
   SQL Server | All date/times are LOCAL clinic time (Amman), no UTC.
   WARNING: this script DROPS and recreates all tables (dev use only).
   Enums stored as numbers:
     Appointments.Status : 0 Pending, 1 Confirmed, 2 CheckedIn,
                           3 Completed, 4 Cancelled, 5 NoShow, 6 Expired
     Appointments.Source : 0 Online, 1 Reception
     DayOfWeek           : 0 Sunday ... 6 Saturday
   ===================================================================== */

IF DB_ID(N'DentalClinicDb') IS NULL
    CREATE DATABASE DentalClinicDb;
GO

USE DentalClinicDb;
GO

/* ---------- Drop (reverse dependency order) ---------- */
DROP TABLE IF EXISTS dbo.AppointmentStatusHistory;
DROP TABLE IF EXISTS dbo.Appointments;
DROP TABLE IF EXISTS dbo.Patients;
DROP TABLE IF EXISTS dbo.DoctorTimeOff;
DROP TABLE IF EXISTS dbo.DoctorSchedules;
DROP TABLE IF EXISTS dbo.DoctorServices;
DROP TABLE IF EXISTS dbo.Services;
DROP TABLE IF EXISTS dbo.Doctors;
DROP TABLE IF EXISTS dbo.Users;
DROP TABLE IF EXISTS dbo.Roles;
DROP TABLE IF EXISTS dbo.ClinicSettings;
GO

/* ---------- Roles ---------- */
CREATE TABLE dbo.Roles (
    Id    TINYINT      NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,   -- 1 Admin, 2 Receptionist, 3 Doctor
    Name  NVARCHAR(30) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE
);

/* ---------- Users (staff only) ---------- */
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    FullName     NVARCHAR(100)  NOT NULL,
    Email        NVARCHAR(150)  NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash NVARCHAR(255)  NOT NULL,                           -- BCrypt hash, never plain text
    RoleId       TINYINT        NOT NULL CONSTRAINT FK_Users_Roles REFERENCES dbo.Roles(Id),
    IsActive     BIT            NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    CreatedAt    DATETIME2(0)   NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME()
);

/* ---------- Doctors ---------- */
CREATE TABLE dbo.Doctors (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Doctors PRIMARY KEY,
    UserId    INT           NOT NULL CONSTRAINT UQ_Doctors_UserId UNIQUE
                            CONSTRAINT FK_Doctors_Users REFERENCES dbo.Users(Id),
    Specialty NVARCHAR(100) NOT NULL,
    Bio       NVARCHAR(500) NULL,
    IsActive  BIT           NOT NULL CONSTRAINT DF_Doctors_IsActive DEFAULT 1
);

/* ---------- Services ---------- */
CREATE TABLE dbo.Services (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Services PRIMARY KEY,
    Name            NVARCHAR(100)  NOT NULL CONSTRAINT UQ_Services_Name UNIQUE,
    DurationMinutes INT            NOT NULL CONSTRAINT CK_Services_Duration CHECK (DurationMinutes BETWEEN 5 AND 480),
    Price           DECIMAL(10,2)  NOT NULL CONSTRAINT CK_Services_Price CHECK (Price >= 0),   -- JOD
    IsActive        BIT            NOT NULL CONSTRAINT DF_Services_IsActive DEFAULT 1
);

/* ---------- DoctorServices (many-to-many) ---------- */
CREATE TABLE dbo.DoctorServices (
    DoctorId  INT NOT NULL CONSTRAINT FK_DoctorServices_Doctors  REFERENCES dbo.Doctors(Id),
    ServiceId INT NOT NULL CONSTRAINT FK_DoctorServices_Services REFERENCES dbo.Services(Id),
    CONSTRAINT PK_DoctorServices PRIMARY KEY (DoctorId, ServiceId)
);

/* ---------- DoctorSchedules (one row per doctor per weekday + optional break) ---------- */
CREATE TABLE dbo.DoctorSchedules (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DoctorSchedules PRIMARY KEY,
    DoctorId   INT     NOT NULL CONSTRAINT FK_DoctorSchedules_Doctors REFERENCES dbo.Doctors(Id),
    DayOfWeek  TINYINT NOT NULL CONSTRAINT CK_DoctorSchedules_Day CHECK (DayOfWeek BETWEEN 0 AND 6),
    StartTime  TIME(0) NOT NULL,
    EndTime    TIME(0) NOT NULL,
    BreakStart TIME(0) NULL,
    BreakEnd   TIME(0) NULL,
    CONSTRAINT UQ_DoctorSchedules_DoctorDay UNIQUE (DoctorId, DayOfWeek),   -- simplest model: one row per day
    CONSTRAINT CK_DoctorSchedules_Hours CHECK (EndTime > StartTime),
    CONSTRAINT CK_DoctorSchedules_Break CHECK (
        (BreakStart IS NULL AND BreakEnd IS NULL)
        OR (BreakStart IS NOT NULL AND BreakEnd IS NOT NULL
            AND BreakEnd > BreakStart AND BreakStart >= StartTime AND BreakEnd <= EndTime)
    )
);

/* ---------- DoctorTimeOff (DoctorId NULL = whole clinic closed) ---------- */
CREATE TABLE dbo.DoctorTimeOff (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DoctorTimeOff PRIMARY KEY,
    DoctorId        INT           NULL CONSTRAINT FK_DoctorTimeOff_Doctors REFERENCES dbo.Doctors(Id),
    StartDateTime   DATETIME2(0)  NOT NULL,
    EndDateTime     DATETIME2(0)  NOT NULL,
    Reason          NVARCHAR(200) NULL,
    CreatedByUserId INT           NOT NULL CONSTRAINT FK_DoctorTimeOff_Users REFERENCES dbo.Users(Id),
    CreatedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_DoctorTimeOff_CreatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT CK_DoctorTimeOff_Range CHECK (EndDateTime > StartDateTime)
);
CREATE INDEX IX_DoctorTimeOff_Doctor_Range
    ON dbo.DoctorTimeOff (DoctorId, StartDateTime, EndDateTime);

/* ---------- Patients (data only, no login) ---------- */
CREATE TABLE dbo.Patients (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Patients PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Phone     NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Patients_Phone UNIQUE,   -- normalized: +9627XXXXXXXX
    CreatedAt DATETIME2(0)  NOT NULL CONSTRAINT DF_Patients_CreatedAt DEFAULT SYSDATETIME()
);

/* ---------- Appointments ---------- */
CREATE TABLE dbo.Appointments (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Appointments PRIMARY KEY,
    PatientId       INT              NOT NULL CONSTRAINT FK_Appointments_Patients  REFERENCES dbo.Patients(Id),
    DoctorId        INT              NOT NULL CONSTRAINT FK_Appointments_Doctors   REFERENCES dbo.Doctors(Id),
    ServiceId       INT              NOT NULL CONSTRAINT FK_Appointments_Services  REFERENCES dbo.Services(Id),
    StartDateTime   DATETIME2(0)     NOT NULL,
    EndDateTime     DATETIME2(0)     NOT NULL,                  -- Start + service duration (stored)
    Status          TINYINT          NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT 0,
    ShortCode       NVARCHAR(8)      NOT NULL CONSTRAINT UQ_Appointments_ShortCode UNIQUE,   -- for WhatsApp
    PublicToken     UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Appointments_Token DEFAULT NEWID()
                                     CONSTRAINT UQ_Appointments_Token UNIQUE,                -- private link
    ExpiresAt       DATETIME2(0)     NULL,                      -- confirmation deadline (Pending only)
    Source          TINYINT          NOT NULL CONSTRAINT DF_Appointments_Source DEFAULT 0,
    NeedsReschedule BIT              NOT NULL CONSTRAINT DF_Appointments_NeedsResched DEFAULT 0,
    PatientNote     NVARCHAR(300)    NULL,
    VisitNotes      NVARCHAR(1000)   NULL,                      -- written by the doctor
    CancelledReason NVARCHAR(200)    NULL,
    CreatedByUserId INT              NULL CONSTRAINT FK_Appointments_Users REFERENCES dbo.Users(Id),  -- NULL = public booking
    CreatedAt       DATETIME2(0)     NOT NULL CONSTRAINT DF_Appointments_CreatedAt DEFAULT SYSDATETIME(),
    UpdatedAt       DATETIME2(0)     NULL,
    CONSTRAINT CK_Appointments_Range  CHECK (EndDateTime > StartDateTime),
    CONSTRAINT CK_Appointments_Status CHECK (Status BETWEEN 0 AND 6),
    CONSTRAINT CK_Appointments_Source CHECK (Source IN (0, 1))
);

-- Main index for the availability query
CREATE INDEX IX_Appointments_Doctor_Start
    ON dbo.Appointments (DoctorId, StartDateTime) INCLUDE (EndDateTime, Status, ExpiresAt);

-- Cleanup of expired pending bookings
CREATE INDEX IX_Appointments_Pending_Expiry
    ON dbo.Appointments (ExpiresAt) WHERE Status = 0;

-- Patient history
CREATE INDEX IX_Appointments_Patient
    ON dbo.Appointments (PatientId);

-- Safety net against double booking of the same start time (active statuses only:
-- Pending, Confirmed, CheckedIn). Partial overlaps are checked in code inside a transaction.
-- NOTE: an unconfirmed Pending that already expired still occupies this index until it is
-- marked Expired, so the booking code must expire stale Pending rows for that slot first.
CREATE UNIQUE INDEX UX_Appointments_Doctor_Start_Active
    ON dbo.Appointments (DoctorId, StartDateTime) WHERE Status <= 2;

/* ---------- AppointmentStatusHistory (audit) ---------- */
CREATE TABLE dbo.AppointmentStatusHistory (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppointmentStatusHistory PRIMARY KEY,
    AppointmentId   INT           NOT NULL CONSTRAINT FK_ApptHistory_Appointments REFERENCES dbo.Appointments(Id),
    FromStatus      TINYINT       NULL,                         -- NULL = creation
    ToStatus        TINYINT       NOT NULL,
    ChangedByUserId INT           NULL CONSTRAINT FK_ApptHistory_Users REFERENCES dbo.Users(Id),  -- NULL = public/system
    ChangedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_ApptHistory_ChangedAt DEFAULT SYSDATETIME(),
    Note            NVARCHAR(200) NULL
);
CREATE INDEX IX_ApptHistory_Appointment ON dbo.AppointmentStatusHistory (AppointmentId);

/* ---------- ClinicSettings (key/value, editable by Admin) ---------- */
CREATE TABLE dbo.ClinicSettings (
    SettingKey   NVARCHAR(100) NOT NULL CONSTRAINT PK_ClinicSettings PRIMARY KEY,
    SettingValue NVARCHAR(200) NOT NULL,
    Description  NVARCHAR(300) NULL
);
GO

PRINT 'Schema created successfully.';