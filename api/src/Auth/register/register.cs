
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/register")]
public class RegisterController : ControllerBase
{
    [HttpPost("super-admin")]
    public async Task<IActionResult> RegSuperAdmin()
    {
        return Ok();
    }
    [HttpPost("sub-admin/{ChurchId:guid}")]
    public async Task<IActionResult> RegSubAdmin(Guid ChurchId)
    {
        return Ok();
    }
    [HttpPost("user/{ChurchId:guid}")]
    public async Task<IActionResult> RegUser(Guid ChurchId)
    {
        return Ok();
    }
}