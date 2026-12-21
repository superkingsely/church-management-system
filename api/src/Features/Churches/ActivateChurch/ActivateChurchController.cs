using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Churches.ActivateChurch;

[ApiController]
[Route("api/churches")]
[Authorize]
public class ActivateChurchController(
    ActivateChurchHandler handler,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpPatch("{churchId:guid}/activate")]
    public async Task<IActionResult> ActivateChurch(
        Guid churchId,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
            return Unauthorized(new
            {
                Message = "Authentication is required."
            });

        try
        {
            await handler.HandleAsync(
                userId.Value, churchId, cancellationToken);

            return Ok(new
            {
                Message = "Church activated successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { ex.Message });
        }
    }
}