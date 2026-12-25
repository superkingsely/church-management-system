
using api.src.Features.Churches.RegisterHeadquarters.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Features.Churches.RegisterHeadquarters;

[ApiController]
[Route("api/churches")]
public class RegisterHeadquartersController(
    RegisterHeadquartersHandler handler) : ControllerBase
{
    [HttpPost("register-headquarters")]
    public async Task<IActionResult> RegisterHeadquarters(
        [FromBody] RegisterHeadquartersRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await handler.HandleAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(RegisterHeadquarters),
                new { churchId = result.ChurchId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
