[HttpPost]
public async Task<IActionResult> Upload(IFormFile file)
{
    if (file.Length > 0)
    {
        await _blobStorage.UploadAsync(file.OpenReadStream(), file.FileName);
        return Ok();
    }
    return BadRequest();
}