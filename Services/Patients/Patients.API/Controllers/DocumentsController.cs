if (!await _scanner.ScanAsync(file.OpenReadStream()))
{
    return BadRequest("Virus detected");
}