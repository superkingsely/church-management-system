
using api.src.Auth.Login.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Auth.Login;

[ApiController]
[Route("api/auth")]
public class LoginController(
    LoginHandler loginHandler,
    IWebHostEnvironment environment) : ControllerBase
{
    private const string RefreshTokenCookieName = "cj_cms_refresh";

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await loginHandler.HandleAsync(
                request,
                cancellationToken);

            Response.Cookies.Append(
                RefreshTokenCookieName,
                result.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = !environment.IsDevelopment(),
                    SameSite = environment.IsDevelopment()
                        ? SameSiteMode.Lax
                        : SameSiteMode.None,
                    Expires = result.RefreshTokenExpiresAt,
                    Path = "/api/auth"
                });

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new
            {
                Message = "Invalid email or password."
            });
        }
    }
}
