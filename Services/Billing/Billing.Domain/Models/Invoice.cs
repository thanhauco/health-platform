namespace Billing.Domain.Models;

public class Invoice
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; }
    public DateTime DueDate { get; set; }
    public ICollection<InvoiceItem> Items { get; set; }
}