namespace Pharmacy.Domain.Models;

public class Prescription
{
    public Guid Id { get; set; }
    public int PatientId { get; set; }
    public string MedicationName { get; set; }
    public string Dosage { get; set; }
    public string Instructions { get; set; }
    public int Refills { get; set; }
    public DateTime DatePrescribed { get; set; }
}