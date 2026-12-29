using api.src.Auth.Me.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Auth.Me;

[ApiController]
[Authorize]
[Route("api/auth")]
public class MeController(MeHandler meHandler) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<MeResponse>> GetMe(
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await meHandler.HandleAsync(cancellationToken);
            return Ok(response);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new
            {
                Message = "The authenticated user account is unavailable."
            });
        }
    }
}
