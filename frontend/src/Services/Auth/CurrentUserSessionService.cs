
using System.Security.Claims;
using frontend.src.Models.Auth.Responses;

namespace frontend.src.Services.Auth;

public class CurrentUserSessionService(
    IApiAuthenticationSessionStore sessionStore,
    ApiAuthenticationClient apiAuthenticationClient)
{
    private const string SessionClaim = "api_session_id";

    private static readonly TimeSpan RefreshThreshold =
        TimeSpan.FromMinutes(1);

    public async Task<MeResponse?> GetCurrentUserAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        if (principal.Identity?.IsAuthenticated != true)
            return null;

        var sessionId = principal.FindFirstValue(SessionClaim);

        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        var session = await sessionStore.GetAsync(
            sessionId,
            cancellationToken);

        if (session is null)
            return null;

        // Refresh before the access token expires.
        if (session.ExpiresAt <= DateTimeOffset.UtcNow.Add(RefreshThreshold))
        {
            try
            {
                session = await apiAuthenticationClient.RefreshAsync(
                    session,
                    cancellationToken);

                // Preserve the existing frontend session ID.
                await sessionStore.UpdateAsync(
                    sessionId,
                    session,
                    cancellationToken);
            }
            catch (UnauthorizedAccessException)
            {
                await sessionStore.RemoveAsync(
                    sessionId,
                    cancellationToken);

                throw;
            }
        }

        return await apiAuthenticationClient.GetCurrentUserAsync(
            session,
            cancellationToken);
    }
}
