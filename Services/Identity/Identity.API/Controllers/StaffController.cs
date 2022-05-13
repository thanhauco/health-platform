[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/v1/[controller]")]
public class StaffController : ControllerBase
{
    // CRUD for staff
}