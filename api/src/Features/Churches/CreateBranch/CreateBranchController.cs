
using api.src.Features.Churches.CreateBranch.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.CreateBranch;

[ApiController]
[Route("api/churches")]
[Authorize]
public class CreateBranchController(
    CreateBranchHandler handler,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpPost("{parentChurchId:guid}/branches")]
    public async Task<IActionResult> CreateBranch(
        Guid parentChurchId,
        [FromBody] CreateBranchRequest request,
        CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID.
        var userId = currentUserService.UserId;

        if (userId is null)
            return Unauthorized(new
            {
                Message = "Authentication is required."
            });

        try
        {
            var response = await handler.HandleAsync(
                userId.Value,
                parentChurchId,
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { Message = ex.Message });
        }
        catch (DbUpdateException)
        {
            // Handles database-level conflicts, including
            // concurrent attempts to use the same slug.
            return Conflict(new
            {
                Message = "The branch could not be created because of a database conflict. Check whether the slug already exists."
            });
        }
    }
}
