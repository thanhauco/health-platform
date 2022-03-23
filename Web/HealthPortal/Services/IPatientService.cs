using HealthPortal.Models;

public interface IPatientService
{
    Task<Patient> GetPatientProfile(int id);
}