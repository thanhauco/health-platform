using System.ComponentModel.DataAnnotations;

namespace Patients.Domain.Models;

public class Patient
{
    public int Id { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public Address Address { get; set; }
    public ICollection<MedicalRecord> MedicalRecords { get; set; }
}