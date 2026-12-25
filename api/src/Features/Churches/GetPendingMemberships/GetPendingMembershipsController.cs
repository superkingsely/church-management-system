
using api.src.Features.Churches.GetPendingMemberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.src.Features.Churches.GetPendingMemberships;

[ApiController]
[Route("api/churches/memberships")]
[Authorize]
public class GetPendingMembershipsController(
    GetPendingMembershipsHandler handler) : ControllerBase
{
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending(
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

        var result = await handler.HandleAsync(
            currentUserId,
            cancellationToken);

        return Ok(result);
    }
}
