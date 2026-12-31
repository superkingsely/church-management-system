
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Churches.GetChurches;

[ApiController]
[Route("api/churches")]
[Authorize]
public class GetChurchesController(
    GetChurchesHandler handler,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetChurches(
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

        var churches = await handler.HandleAsync(
            userId.Value,
            cancellationToken);

        return Ok(churches);
    }
}
