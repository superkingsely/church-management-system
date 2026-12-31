
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using frontend.src.Models.Churches;
using frontend.src.Services.Auth;

namespace frontend.src.Services.Churches;

public class ChurchesService(
    AuthenticatedApiClient authenticatedApiClient)
{
    public async Task<ChurchesResponse> GetChurchesAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/churches");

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
                "You do not have permission to view churches.");
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<ChurchesResponse>(
                cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "The churches response was empty.");
    }
}
