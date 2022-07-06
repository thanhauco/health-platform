[HttpPost("csv")]
public async Task<IActionResult> ImportCsv(IFormFile file)
{
    await _importer.ImportAsync(file.OpenReadStream());
    return Accepted();
}