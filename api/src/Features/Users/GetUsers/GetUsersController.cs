
using api.src.Auth.Jwt.Interfaces;
using api.src.Features.Users.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Users.GetUsers;

[ApiController]
[Route("api/users")]
[Authorize]
public class GetUsersController(
    GetUsersHandler handler,
    ICurrentUserService currentUserService,
    IUserAuthorizationService authorizationService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Unauthorized(new
            {
                Message = "Authentication is required."
            });
        }

        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            userId.Value,
            cancellationToken);

        if (!isSuperAdmin)
        {
            return Forbid();
        }

        var users = await handler.HandleAsync(
            page,
            pageSize,
            cancellationToken);

        return Ok(users);
    }
}
