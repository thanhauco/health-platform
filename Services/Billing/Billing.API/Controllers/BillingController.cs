[HttpPost("pay")]
public async Task<IActionResult> PayInvoice(int invoiceId, [FromBody] PaymentRequest request)
{
    // Payment logic
    return Ok();
}