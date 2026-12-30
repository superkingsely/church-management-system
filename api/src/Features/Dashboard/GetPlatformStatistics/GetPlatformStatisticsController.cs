
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Dashboard.GetPlatformStatistics;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class GetPlatformStatisticsController(
    GetPlatformStatisticsHandler handler,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("platform-statistics")]
    public async Task<IActionResult> GetPlatformStatistics(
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
            var statistics = await handler.HandleAsync(
                userId.Value,
                cancellationToken);

            return Ok(statistics);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
