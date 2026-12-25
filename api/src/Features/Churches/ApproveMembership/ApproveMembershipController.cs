
using api.src.Features.Churches.ApproveMembership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.src.Features.Churches.ApproveMembership;

[ApiController]
[Route("api/churches/memberships")]
[Authorize]
public class ApproveMembershipController(
    ApproveMembershipHandler handler) : ControllerBase
{
    [HttpPatch("{membershipId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid membershipId,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var currentUserId))
            return Unauthorized(new
            {
                message = "Unable to identify the authenticated user."
            });

        try
        {
            var result = await handler.HandleAsync(
                membershipId,
                currentUserId,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
    }
}
