
using api.src.Features.Churches.GetActiveMembers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.src.Features.Churches.GetActiveMembers;

[ApiController]
[Route("api/churches")]
[Authorize]
public class GetActiveMembersController(
    GetActiveMembersHandler handler) : ControllerBase
{
    [HttpGet("{churchId:guid}/members/active")]
    public async Task<IActionResult> GetActiveMembers(
        Guid churchId,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var currentUserId))
        {
            return Unauthorized(new
            {
                message = "Unable to identify the authenticated user."
            });
        }

        try
        {
            var result = await handler.HandleAsync(
                churchId,
                currentUserId,
                cancellationToken);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                message = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }
}
