namespace Appointments.Domain.Models;

public class Appointment
{
    public Guid Id { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime ScheduledTime { get; set; }
    public TimeSpan Duration { get; set; }
    public string Status { get; set; }
    public string Notes { get; set; }
}