using HealthPortal.Models;

public interface IAppointmentService
{
    Task<List<Appointment>> GetMyAppointments(int patientId);
}