using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Alive");
    }
}
