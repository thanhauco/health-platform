using Microsoft.AspNetCore.Mvc;

namespace Pharmacy.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PrescriptionsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreatePrescription(Prescription prescription)
    {
        // Save and send to pharmacy network
        return Ok(prescription);
    }
}