using Microsoft.AspNetCore.Mvc;
using Appointments.Domain.Models;

namespace Appointments.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AppointmentsController : ControllerBase
{
    [HttpPost]
    public IActionResult Schedule(Appointment appointment)
    {
        // Logic to schedule
        return Ok(appointment);
    }
}