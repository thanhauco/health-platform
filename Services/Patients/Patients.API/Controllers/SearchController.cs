[HttpGet]
public async Task<IActionResult> Search([FromQuery] string q)
{
    var results = await _repository.SearchAsync(q);
    return Ok(results);
}