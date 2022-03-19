namespace Appointments.API.IntegrationEvents;

public record AppointmentScheduledEvent(Guid AppointmentId, int PatientId, DateTime ScheduledTime);