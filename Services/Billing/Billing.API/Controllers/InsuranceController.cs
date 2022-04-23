[HttpPost("verify")]
public async Task<IActionResult> Verify([FromBody] InsuranceVerificationRequest request)
{
    var result = await _insuranceService.VerifyCoverage(request.PolicyNumber, request.ProviderId);
    return Ok(new { Covered = result });
}