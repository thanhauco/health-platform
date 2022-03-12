using Microsoft.AspNetCore.Mvc;

namespace Appointments.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DoctorsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetDoctors() => Ok(new List<string>());
}