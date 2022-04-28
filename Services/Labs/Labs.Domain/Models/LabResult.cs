namespace Labs.Domain.Models;

public class LabResult
{
    public Guid Id { get; set; }
    public int PatientId { get; set; }
    public string TestName { get; set; }
    public string ResultValue { get; set; }
    public string ReferenceRange { get; set; }
    public string Units { get; set; }
    public DateTime TestDate { get; set; }
}