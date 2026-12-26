namespace Clinic.Application.Availability;

public enum DayStatus
{
    Available,
    FullyBooked,
    NotWorking,      
    DoctorOnLeave,   
    ClinicClosed,    
    Past,            
    OutOfRange       
}

public sealed record CalendarDay(DateOnly Date, DayStatus Status)
{
    public bool IsBookable => Status == DayStatus.Available;
}