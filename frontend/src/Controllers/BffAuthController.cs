
using System.Security.Claims;
using frontend.src.Models.Auth.Requests;
using frontend.src.Services.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace frontend.src.Controllers;

[Route("auth")]
public class BffAuthController(
    ApiAuthenticationClient apiAuthenticationClient,
    IApiAuthenticationSessionStore sessionStore,
    ILogger<BffAuthController> logger) : Controller
{
    private const string SessionClaim = "api_session_id";

    [AllowAnonymous]
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        [FromForm] LoginRequest request,
        [FromQuery] string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
           return Redirect("/login?error=validation");

        string? sessionId = null;

        try
        {
            var apiSession = await apiAuthenticationClient.LoginAsync(
                request,
                cancellationToken);

            sessionId = await sessionStore.StoreAsync(
                apiSession,
                cancellationToken);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, apiSession.User.UserId.ToString()),
                new(ClaimTypes.Name, apiSession.User.Email),
                new(SessionClaim, sessionId)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var authenticationProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authenticationProperties);

            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return Redirect("/dashboard");
        }
        catch (UnauthorizedAccessException)
        {
            return Redirect("/login?error=invalid");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Frontend login failed.");

            if (sessionId is not null)
            {
                await sessionStore.RemoveAsync(
                    sessionId,
                    cancellationToken);
            }

            return Redirect("/login?error=server");
        }
    }

    [Authorize]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        var sessionId = User.FindFirstValue(SessionClaim);

        try
        {
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                var apiSession = await sessionStore.GetAsync(
                    sessionId,
                    cancellationToken);

                if (apiSession is not null)
                {
                    await apiAuthenticationClient.LogoutAsync(
                        apiSession,
                        cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "API logout failed. Local frontend session will still be terminated.");
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                await sessionStore.RemoveAsync(
                    sessionId,
                    cancellationToken);
            }

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }

        return Redirect("/login");
    }
}
