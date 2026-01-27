using Microsoft.AspNetCore.Mvc;

namespace Battleship.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HealthController : ControllerBase
{
    // API này cực nhẹ, chỉ để giữ server sống
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Alive");
    }
}
