
using System.Net.Http.Headers;
using System.Security.Claims;

namespace frontend.src.Services.Auth;

public class AuthenticatedApiClient(
    IHttpClientFactory httpClientFactory,
    IApiAuthenticationSessionStore sessionStore,
    ApiAuthenticationClient apiAuthenticationClient)
{
    private const string SessionClaim = "api_session_id";

    private static readonly TimeSpan RefreshThreshold =
        TimeSpan.FromMinutes(1);

    public async Task<HttpResponseMessage> SendAsync(
        ClaimsPrincipal principal,
        HttpRequestMessage request,
        CancellationToken cancellationToken = default)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException(
                "You must be signed in to perform this request.");
        }

        var sessionId = principal.FindFirstValue(SessionClaim);

        if (string.IsNullOrWhiteSpace(sessionId))
        {
            throw new UnauthorizedAccessException(
                "Your authentication session could not be found.");
        }

        var session = await sessionStore.GetAsync(
            sessionId,
            cancellationToken);

        if (session is null)
        {
            throw new UnauthorizedAccessException(
                "Your session has expired. Please sign in again.");
        }

        // Refresh the API access token before expiration.
        if (session.ExpiresAt <= DateTimeOffset.UtcNow.Add(RefreshThreshold))
        {
            try
            {
                session = await apiAuthenticationClient.RefreshAsync(
                    session,
                    cancellationToken);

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

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                session.AccessToken);

        var httpClient = httpClientFactory.CreateClient("CJ CMS API");

        return await httpClient.SendAsync(
            request,
            cancellationToken);
    }
}
