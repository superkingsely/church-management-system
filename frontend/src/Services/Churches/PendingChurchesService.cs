
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using frontend.src.Models.Churches;
using frontend.src.Services.Auth;

namespace frontend.src.Services.Churches;

public class PendingChurchesService(
    AuthenticatedApiClient authenticatedApiClient)
{
    public async Task<PendingChurchesResponse> GetPendingChurchesAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/churches/pending");

        using var response = await authenticatedApiClient.SendAsync(
            principal,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Your session has expired. Please sign in again.");
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException(
                "You do not have permission to view pending churches.");
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<PendingChurchesResponse>(
                cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "The pending churches response was empty.");
    }

    public async Task ActivateChurchAsync(
        ClaimsPrincipal principal,
        Guid churchId,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            $"api/churches/{churchId}/activate");

        using var response = await authenticatedApiClient.SendAsync(
            principal,
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Your session has expired. Please sign in again.");
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException(
                "Only a Super Administrator can activate a headquarters.");
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException(
                "The church could not be found.");
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            var message = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(message)
                    ? "The church cannot be activated in its current state."
                    : message);
        }

        response.EnsureSuccessStatusCode();
    }
}
