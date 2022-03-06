using Microsoft.AspNetCore.Mvc;

namespace Patients.API.Controllers;

[ApiController]
[Route("api/v1/patients/{patientId}/history")]
public class MedicalHistoryController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHistory(int patientId) => Ok(new List<string>());
}