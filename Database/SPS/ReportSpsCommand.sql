USE [DentalClinicDb];
GO

CREATE OR ALTER PROCEDURE dbo.sp_DoctorPatientReport
    @FromDate DATE,
    @ToDate   DATE,
    @DoctorId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.Id AS DoctorId,
        COALESCE(u.FullName, d.Specialty, CONCAT('Doctor #', d.Id)) AS DoctorName,
        COUNT(a.Id) AS TotalAppointments,
        SUM(CASE WHEN a.Status IN (2, 3) THEN 1 ELSE 0 END) AS SeenAppointments,
        COUNT(DISTINCT CASE WHEN a.Status IN (2, 3) THEN a.PatientId END) AS UniquePatientsSeen,
        SUM(CASE WHEN a.Status = 3 THEN 1 ELSE 0 END) AS CompletedCount,
        SUM(CASE WHEN a.Status = 4 THEN 1 ELSE 0 END) AS CancelledCount,
        SUM(CASE WHEN a.Status = 5 THEN 1 ELSE 0 END) AS NoShowCount
    FROM dbo.Doctors d
    LEFT JOIN dbo.Users u
        ON u.Id = d.UserId
    LEFT JOIN dbo.Appointments a
        ON a.DoctorId = d.Id
       AND CAST(a.StartDateTime AS DATE) >= @FromDate
       AND CAST(a.StartDateTime AS DATE) <= @ToDate
    WHERE (@DoctorId IS NULL OR d.Id = @DoctorId)
    GROUP BY
        d.Id,
        u.FullName,
        d.Specialty
    ORDER BY
        SeenAppointments DESC,
        DoctorName ASC;
END;
GO

EXEC dbo.sp_DoctorPatientReport
    @FromDate = '2026-12-01',
    @ToDate   = '2026-12-31',
    @DoctorId = NULL;
GO