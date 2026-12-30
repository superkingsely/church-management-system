
using api.src.Features.Users.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Churches.GetPendingChurches;

[ApiController]
[Route("api/churches")]
[Authorize]
public class GetPendingChurchesController(
    GetPendingChurchesHandler handler,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingChurches(
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Unauthorized(new
            {
                Message = "Authentication is required."
            });
        }

        try
        {
            var churches = await handler.HandleAsync(
                userId.Value,
                cancellationToken);

            return Ok(new
            {
                Count = churches.Count,
                Items = churches
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
