
using api.src.Features.Churches.ActivateBranch;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Churches.ActivateBranch;

[ApiController]
[Route("api/churches/branches")]
[Authorize]
public class ActivateBranchController(
    ActivateBranchHandler handler,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpPatch("{branchId:guid}/activate")]
    public async Task<IActionResult> ActivateBranch(
        Guid branchId,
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
                userId.Value,
                branchId,
                cancellationToken);

            return Ok(new
            {
                Message = "Branch activated successfully."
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
