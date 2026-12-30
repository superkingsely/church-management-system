
using System.Net;
using System.Security.Claims;
using System.Net.Http.Json;
using frontend.src.Models.Dashboard;
using frontend.src.Services.Auth;

namespace frontend.src.Services.Dashboard;

public class PlatformDashboardService(
    AuthenticatedApiClient authenticatedApiClient)
{
    public async Task<PlatformStatisticsResponse> GetStatisticsAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/dashboard/platform-statistics");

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
                "You do not have permission to view platform statistics.");
        }

        response.EnsureSuccessStatusCode();

        var statistics = await response.Content
            .ReadFromJsonAsync<PlatformStatisticsResponse>(
                cancellationToken: cancellationToken);

        return statistics ?? throw new InvalidOperationException(
            "The platform statistics response was empty.");
    }
}
