
using api.src.Features.Users.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Users.Controllers;

[ApiController]
[Route("api/test-auth")]
[Authorize]
public class AuthTestController(
    ICurrentUserService currentUserService,
    IUserAuthorizationService authorizationService) : ControllerBase
{
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        return Ok(new
        {
            Message = "JWT authentication successful!",
            UserId = currentUserService.UserId
        });
    }

    [HttpGet("churches/{churchId:guid}/access")]
    public async Task<IActionResult> CheckChurchAccess(
        Guid churchId,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
            return Unauthorized();

        var canAccess = await authorizationService.CanAccessChurchAsync(
            userId.Value,
            churchId,
            cancellationToken);

        return Ok(new
        {
            ChurchId = churchId,
            CanAccessChurch = canAccess
        });
    }

    [HttpGet("churches/{churchId:guid}/roles/{roleCode}")]
    public async Task<IActionResult> CheckChurchRole(
        Guid churchId,
        string roleCode,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
            return Unauthorized();

        var hasRole = await authorizationService.HasChurchRoleAsync(
            userId.Value,
            churchId,
            roleCode,
            cancellationToken);

        return Ok(new
        {
            ChurchId = churchId,
            RoleCode = roleCode,
            HasRole = hasRole
        });
    }
}
