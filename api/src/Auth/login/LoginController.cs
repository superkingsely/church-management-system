
using api.src.Auth.Login.DTOs;
using api.src.Auth.RefreshTokens;
using api.src.Auth.RefreshTokens.handler;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Auth.Login;

[ApiController]
[Route("api/auth")]
public class LoginController(
    LoginHandler loginHandler,
    RefreshTokenHandler refreshTokenHandler,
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

            SetRefreshTokenCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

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

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        CancellationToken cancellationToken)
    {
        try
        {
            var refreshToken = Request.Cookies[
                RefreshTokenCookieName];

            var result = await refreshTokenHandler.HandleAsync(
                refreshToken,
                cancellationToken);

            SetRefreshTokenCookie(
                result.RefreshToken,
                result.RefreshTokenExpiresAt);

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException ex)
        {
            ClearRefreshTokenCookie();

            return Unauthorized(new
            {
                Message = ex.Message
            });
        }
    }

    private void SetRefreshTokenCookie(
        string token,
        DateTimeOffset expiresAt)
    {
        Response.Cookies.Append(
            RefreshTokenCookieName,
            token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !environment.IsDevelopment(),
                SameSite = environment.IsDevelopment()
                    ? SameSiteMode.Lax
                    : SameSiteMode.None,
                Expires = expiresAt,
                Path = "/api/auth"
            });
    }

    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(
            RefreshTokenCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !environment.IsDevelopment(),
                SameSite = environment.IsDevelopment()
                    ? SameSiteMode.Lax
                    : SameSiteMode.None,
                Path = "/api/auth"
            });
    }


    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[
            RefreshTokenCookieName];

        await refreshTokenHandler.RevokeAsync(
            refreshToken,
            cancellationToken);

        // Remove the refresh-token cookie from the client.
        ClearRefreshTokenCookie();

        return Ok(new
        {
            Message = "You have been logged out successfully."
        });
    }



}
