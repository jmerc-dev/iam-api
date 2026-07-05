
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // [HttpPost("login")]
    // public IActionResult Login([FromBody] LoginRequest request)
    // {
    //     // Implementation for login logic
    //     return Ok();
    // }

    [HttpGet("test")]
    public async Task<IActionResult> Test()
    {
        return Ok("Test endpoint is working.");
    }
}