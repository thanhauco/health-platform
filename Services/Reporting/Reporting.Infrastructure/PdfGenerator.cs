using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

public class PdfGenerator
{
    public async Task<byte[]> GenerateSummaryAsync(int patientId)
    {
        using var stream = new MemoryStream();
        var writer = new PdfWriter(stream);
        var pdf = new PdfDocument(writer);
        var document = new Document(pdf);
        document.Add(new Paragraph("Patient Summary"));
        document.Close();
        return stream.ToArray();
    }
}