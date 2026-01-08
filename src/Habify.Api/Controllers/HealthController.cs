using Microsoft.AspNetCore.Mvc;

namespace Habify.Api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Habify API is running");
    }
}
