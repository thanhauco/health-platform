namespace Patients.API.IntegrationEvents;

public record PatientRegisteredEvent(int PatientId, string FirstName, string LastName, string Email);