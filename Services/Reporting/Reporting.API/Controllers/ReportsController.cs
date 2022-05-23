[HttpGet("patient-summary/{id}")]
public async Task<IActionResult> GetPatientSummary(int id)
{
    var pdf = await _pdfGenerator.GenerateSummaryAsync(id);
    return File(pdf, "application/pdf", "summary.pdf");
}