using Microsoft.AspNetCore.Mvc;

namespace DataManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "API is working", timestamp = DateTime.UtcNow });
    }
}