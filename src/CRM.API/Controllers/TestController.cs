using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace CRM.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[AllowAnonymous]
public class TestController : ControllerBase
{
    [HttpGet("hash-password")]
    public IActionResult HashPassword([FromQuery] string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return BadRequest(new { message = "Password is required" });
        }

        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var hash = Convert.ToBase64String(hashedBytes);

        return Ok(new { password, hash });
    }
}
