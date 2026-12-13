using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.src.Features.Users.Controllers;

[ApiController]
[Route("api/test-auth")]
public class AuthTestController : ControllerBase
{
    [Authorize]
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        var userId = User.FindFirstValue("sub");

        var email = User.FindFirstValue(ClaimTypes.Email);

        return Ok(new
        {
            Message = "JWT authentication successful!",
            UserId = userId,
            Email = email
        });
    }
}