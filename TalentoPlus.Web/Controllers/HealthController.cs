using Microsoft.AspNetCore.Mvc;

namespace TalentoPlus.Web.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "ok", time = DateTime.UtcNow });
    }
}