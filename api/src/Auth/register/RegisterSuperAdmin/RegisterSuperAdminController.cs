
using api.src.Features.Registration.RegisterSuperAdmin.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Registration.RegisterSuperAdmin;

[ApiController]
[Route("api/registration/super-admin")]
public class RegisterSuperAdminController(
    RegisterSuperAdminHandler handler) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("bootstrap")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterSuperAdminRequest request,
        [FromHeader(Name = "X-Bootstrap-Secret")]
        string? bootstrapSecret,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await handler.HandleAsync(
                request,
                bootstrapSecret,
                cancellationToken);

            return Created(
                $"/api/users/{result.UserId}",
                result);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new
            {
                message = "Invalid bootstrap credentials."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }
}
