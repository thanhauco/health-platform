namespace Appointments.Domain.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Specialty { get; set; }
    public string LicenseNumber { get; set; }
}