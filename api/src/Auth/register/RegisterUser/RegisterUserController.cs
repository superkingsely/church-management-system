
using api.src.Auth.Register.RegisterUser.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Auth.Register.RegisterUser;

[ApiController]
[Route("api/auth/register")]
public class RegisterUserController(
    RegisterUserHandler handler) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("user/{churchId:guid}")]
    public async Task<IActionResult> Register(
        Guid churchId,
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await handler.HandleAsync(
                churchId,
                request,
                cancellationToken);

            return Created(
                $"/api/users/{result.UserId}",
                result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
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
