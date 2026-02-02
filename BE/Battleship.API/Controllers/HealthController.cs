using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[Route("api/health")]
[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Alive");
    }
}
