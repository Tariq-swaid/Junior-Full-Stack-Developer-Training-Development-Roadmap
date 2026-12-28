/* =====================================================================
   Dental Clinic Booking System - 02_seed.sql
   Sample data for development and demo. Run AFTER 01_schema.sql.
   All staff accounts use the dev password:  Clinic@123   (BCrypt hash below)
   Dates are relative to "today", so the demo always has upcoming data.
   ===================================================================== */

USE DentalClinicDb;
GO

SET NOCOUNT ON;

/* ---------- Roles ---------- */
INSERT INTO dbo.Roles (Id, Name) VALUES (1, N'Admin'), (2, N'Receptionist'), (3, N'Doctor');

/* ---------- Users (password for all: Clinic@123) ---------- */
DECLARE @Hash NVARCHAR(255) = N'$2a$11$Ex.vmRIQfPNDZrcdemgQuO7FblZ2kY4t8kFYAx/d7y8VYH6lZcvk.';

INSERT INTO dbo.Users (FullName, Email, PasswordHash, RoleId) VALUES
 (N'Clinic Admin',      N'admin@clinic.local',     @Hash, 1),
 (N'Hala Reception',    N'reception@clinic.local', @Hash, 2),
 (N'Dr. Layla Haddad',  N'layla@clinic.local',     @Hash, 3),
 (N'Dr. Omar Nasser',   N'omar@clinic.local',      @Hash, 3),
 (N'Dr. Rana Saleh',    N'rana@clinic.local',      @Hash, 3);

DECLARE @AdminId INT = (SELECT Id FROM dbo.Users WHERE Email = N'admin@clinic.local');
DECLARE @RecId   INT = (SELECT Id FROM dbo.Users WHERE Email = N'reception@clinic.local');

/* ---------- Doctors ---------- */
INSERT INTO dbo.Doctors (UserId, Specialty, Bio)
SELECT u.Id, v.Specialty, v.Bio
FROM (VALUES
  (N'layla@clinic.local', N'General Dentistry', N'Check-ups, cleaning, fillings and extractions.'),
  (N'omar@clinic.local',  N'Endodontics',       N'Root canal treatments and complex restorations.'),
  (N'rana@clinic.local',  N'Cosmetic Dentistry',N'Teeth whitening and smile design.')
) v(Email, Specialty, Bio)
JOIN dbo.Users u ON u.Email = v.Email;

/* ---------- Services (price in JOD) ---------- */
INSERT INTO dbo.Services (Name, DurationMinutes, Price) VALUES
 (N'Check-up',        30,  10.00),
 (N'Teeth Cleaning',  45,  25.00),
 (N'Filling',         60,  40.00),
 (N'Root Canal',      60, 120.00),
 (N'Tooth Extraction',30,  20.00),
 (N'Teeth Whitening', 60,  90.00);

/* ---------- DoctorServices ---------- */
INSERT INTO dbo.DoctorServices (DoctorId, ServiceId)
SELECT d.Id, s.Id
FROM (VALUES
  (N'layla@clinic.local', N'Check-up'),
  (N'layla@clinic.local', N'Teeth Cleaning'),
  (N'layla@clinic.local', N'Filling'),
  (N'layla@clinic.local', N'Tooth Extraction'),
  (N'omar@clinic.local',  N'Check-up'),
  (N'omar@clinic.local',  N'Filling'),
  (N'omar@clinic.local',  N'Root Canal'),
  (N'omar@clinic.local',  N'Tooth Extraction'),
  (N'rana@clinic.local',  N'Check-up'),
  (N'rana@clinic.local',  N'Teeth Cleaning'),
  (N'rana@clinic.local',  N'Teeth Whitening')
) v(Email, ServiceName)
JOIN dbo.Users u    ON u.Email = v.Email
JOIN dbo.Doctors d  ON d.UserId = u.Id
JOIN dbo.Services s ON s.Name = v.ServiceName;

/* ---------- DoctorSchedules (0 = Sunday ... 6 = Saturday; Fri/Sat = no rows = off) ---------- */
-- Dr. Layla: Sun-Thu 09:00-17:00, break 13:00-14:00
INSERT INTO dbo.DoctorSchedules (DoctorId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd)
SELECT d.Id, w.Day, '09:00', '17:00', '13:00', '14:00'
FROM dbo.Doctors d
JOIN dbo.Users u ON u.Id = d.UserId AND u.Email = N'layla@clinic.local'
CROSS JOIN (VALUES (0),(1),(2),(3),(4)) w(Day);

-- Dr. Omar: Sun-Wed 10:00-18:00, break 14:00-14:30
INSERT INTO dbo.DoctorSchedules (DoctorId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd)
SELECT d.Id, w.Day, '10:00', '18:00', '14:00', '14:30'
FROM dbo.Doctors d
JOIN dbo.Users u ON u.Id = d.UserId AND u.Email = N'omar@clinic.local'
CROSS JOIN (VALUES (0),(1),(2),(3)) w(Day);

-- Dr. Rana: Sun, Tue, Thu 14:00-20:00, no break
INSERT INTO dbo.DoctorSchedules (DoctorId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd)
SELECT d.Id, w.Day, '14:00', '20:00', NULL, NULL
FROM dbo.Doctors d
JOIN dbo.Users u ON u.Id = d.UserId AND u.Email = N'rana@clinic.local'
CROSS JOIN (VALUES (0),(2),(4)) w(Day);

/* ---------- Relative dates ----------
   @D0..@D4 = Sunday..Thursday of the next work week (midnight).
   1900-01-07 was a Sunday, so (days since it) % 7 gives 0 for Sunday. */
DECLARE @Today DATETIME2(0) = CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0));
DECLARE @D0 DATETIME2(0) = DATEADD(DAY, 7 - (DATEDIFF(DAY, '19000107', @Today) % 7), @Today);
DECLARE @D1 DATETIME2(0) = DATEADD(DAY, 1, @D0);
DECLARE @D2 DATETIME2(0) = DATEADD(DAY, 2, @D0);
DECLARE @D3 DATETIME2(0) = DATEADD(DAY, 3, @D0);
DECLARE @D4 DATETIME2(0) = DATEADD(DAY, 4, @D0);

/* ---------- DoctorTimeOff ---------- */
-- Clinic closed on Thursday (public holiday sample)
INSERT INTO dbo.DoctorTimeOff (DoctorId, StartDateTime, EndDateTime, Reason, CreatedByUserId)
VALUES (NULL, @D4, DATEADD(DAY, 1, @D4), N'Public holiday (sample)', @AdminId);

-- Dr. Rana on leave all day Tuesday
INSERT INTO dbo.DoctorTimeOff (DoctorId, StartDateTime, EndDateTime, Reason, CreatedByUserId)
SELECT d.Id, @D2, DATEADD(DAY, 1, @D2), N'Annual leave (sample)', @AdminId
FROM dbo.Doctors d JOIN dbo.Users u ON u.Id = d.UserId AND u.Email = N'rana@clinic.local';

/* ---------- Patients (phones normalized to +9627XXXXXXXX) ---------- */
INSERT INTO dbo.Patients (FullName, Phone) VALUES
 (N'Sara Mansour',  N'+962791110001'),
 (N'Khaled Yousef', N'+962791110002'),
 (N'Dana Abu Ali',  N'+962791110003'),
 (N'Yazan Qasem',   N'+962791110004'),
 (N'Lina Barakat',  N'+962791110005');

/* ---------- Appointments ----------
   Times are minutes after midnight: 540 = 09:00, 600 = 10:00, 660 = 11:00, 630 = 10:30,
   870 = 14:30, 900 = 15:00. EndDateTime = Start + service duration. */
INSERT INTO dbo.Appointments
    (PatientId, DoctorId, ServiceId, StartDateTime, EndDateTime, Status, ShortCode,
     ExpiresAt, Source, NeedsReschedule, PatientNote, VisitNotes, CancelledReason, CreatedByUserId)
SELECT p.Id, d.Id, s.Id, v.StartDT, DATEADD(MINUTE, s.DurationMinutes, v.StartDT), v.Status, v.Code,
       v.ExpiresAt, v.Source, v.NeedsResched, v.PatientNote, v.VisitNotes, v.CancelReason, v.CreatedBy
FROM (VALUES
 -- Upcoming
 (N'+962791110001', N'layla@clinic.local', N'Check-up',       DATEADD(MINUTE, 540, @D0), 1, N'K7M2QX', CAST(NULL AS DATETIME2(0)), 0, 0, N'First visit',        CAST(NULL AS NVARCHAR(1000)), CAST(NULL AS NVARCHAR(200)), CAST(NULL AS INT)),
 (N'+962791110002', N'layla@clinic.local', N'Teeth Cleaning', DATEADD(MINUTE, 600, @D0), 0, N'B4T9ZP', DATEADD(HOUR, 2, SYSDATETIME()), 0, 0, NULL,                NULL, NULL, NULL),
 (N'+962791110003', N'layla@clinic.local', N'Filling',        DATEADD(MINUTE, 660, @D1), 1, N'R2D8WN', NULL,                          1, 0, N'Booked by phone',  NULL, NULL, @RecId),
 (N'+962791110004', N'omar@clinic.local',  N'Root Canal',     DATEADD(MINUTE, 630, @D1), 1, N'H5J3VC', NULL,                          0, 0, N'Tooth pain',       NULL, NULL, NULL),
 (N'+962791110005', N'omar@clinic.local',  N'Tooth Extraction',DATEADD(MINUTE, 900, @D2), 0, N'M9X6LE', DATEADD(HOUR, 2, SYSDATETIME()), 0, 0, NULL,              NULL, NULL, NULL),
 (N'+962791110001', N'rana@clinic.local',  N'Teeth Cleaning', DATEADD(MINUTE, 870, @D0), 1, N'T3Q7YA', NULL,                          0, 0, NULL,                NULL, NULL, NULL),
 -- Conflicts with Dr. Rana's leave on Tuesday -> flagged for rescheduling
 (N'+962791110002', N'rana@clinic.local',  N'Teeth Whitening',DATEADD(MINUTE, 900, @D2), 1, N'W8N4KF', NULL,                          0, 1, N'Before a wedding', NULL, NULL, NULL),
 -- History
 (N'+962791110003', N'layla@clinic.local', N'Check-up',       DATEADD(MINUTE, 600, DATEADD(DAY, -3, @Today)), 3, N'C6P1ZD', NULL, 0, 0, NULL, N'Healthy teeth. Recommended cleaning in 6 months.', NULL, NULL),
 (N'+962791110004', N'layla@clinic.local', N'Teeth Cleaning', DATEADD(MINUTE, 660, DATEADD(DAY, -4, @Today)), 5, N'N2V5GB', NULL, 0, 0, NULL, NULL, NULL, NULL),
 (N'+962791110005', N'omar@clinic.local',  N'Filling',        DATEADD(MINUTE, 720, DATEADD(DAY, -2, @Today)), 4, N'Z9L3HS', NULL, 0, 0, NULL, NULL, N'Patient cancelled by phone', @RecId),
 (N'+962791110001', N'layla@clinic.local', N'Tooth Extraction',DATEADD(MINUTE, 540, DATEADD(DAY, -5, @Today)), 6, N'E4U8RT', NULL, 0, 0, NULL, NULL, NULL, NULL)
) v(Phone, DoctorEmail, ServiceName, StartDT, Status, Code, ExpiresAt, Source, NeedsResched,
    PatientNote, VisitNotes, CancelReason, CreatedBy)
JOIN dbo.Patients p ON p.Phone = v.Phone
JOIN dbo.Users u    ON u.Email = v.DoctorEmail
JOIN dbo.Doctors d  ON d.UserId = u.Id
JOIN dbo.Services s ON s.Name = v.ServiceName;

/* ---------- AppointmentStatusHistory (basic audit trail for the seed data) ---------- */
INSERT INTO dbo.AppointmentStatusHistory (AppointmentId, FromStatus, ToStatus, ChangedByUserId, Note)
SELECT Id, NULL, 0, CreatedByUserId, N'Created' FROM dbo.Appointments;

INSERT INTO dbo.AppointmentStatusHistory (AppointmentId, FromStatus, ToStatus, ChangedByUserId, Note)
SELECT Id, 0, Status, @RecId, N'Seed data' FROM dbo.Appointments WHERE Status > 0;

/* ---------- ClinicSettings ---------- */
INSERT INTO dbo.ClinicSettings (SettingKey, SettingValue, Description) VALUES
 (N'ConfirmationTimeoutMinutes',    N'120',          N'Minutes before an unconfirmed (Pending) booking expires'),
 (N'CancellationCutoffHours',       N'2',            N'Patients cannot cancel within this many hours of the appointment'),
 (N'MinBookingLeadMinutes',         N'60',           N'Earliest bookable time from now'),
 (N'MaxActiveAppointmentsPerPhone', N'2',            N'Max upcoming Pending/Confirmed appointments per phone number'),
 (N'SlotStepMinutes',               N'15',           N'Step used when generating available time slots'),
 (N'BookingHorizonDays',            N'60',           N'How many days ahead patients can book'),
 (N'ClinicWhatsappNumber',          N'962790000000', N'Number that receives the confirmation WhatsApp message (no +)'),
 (N'Currency',                      N'JOD',          N'Display currency');
GO

PRINT 'Seed data inserted successfully.';

/* ---------- Quick check ---------- */
SELECT 'Users' AS TableName, COUNT(*) AS Rows FROM dbo.Users
UNION ALL SELECT 'Doctors', COUNT(*) FROM dbo.Doctors
UNION ALL SELECT 'Services', COUNT(*) FROM dbo.Services
UNION ALL SELECT 'DoctorSchedules', COUNT(*) FROM dbo.DoctorSchedules
UNION ALL SELECT 'DoctorTimeOff', COUNT(*) FROM dbo.DoctorTimeOff
UNION ALL SELECT 'Patients', COUNT(*) FROM dbo.Patients
UNION ALL SELECT 'Appointments', COUNT(*) FROM dbo.Appointments
UNION ALL SELECT 'AppointmentStatusHistory', COUNT(*) FROM dbo.AppointmentStatusHistory
UNION ALL SELECT 'ClinicSettings', COUNT(*) FROM dbo.ClinicSettings;