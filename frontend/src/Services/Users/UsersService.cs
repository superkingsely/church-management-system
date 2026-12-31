
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using frontend.src.Models.Users;
using frontend.src.Services.Auth;

namespace frontend.src.Services.Users;

public class UsersService(AuthenticatedApiClient authenticatedApiClient)
{
    public async Task<UsersResponse> GetUsersAsync(
        ClaimsPrincipal principal,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var requestUrl = $"api/users?page={page}&pageSize={pageSize}";

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            requestUrl);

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
                "You do not have permission to view users.");
        }

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<UsersResponse>(
            cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "The users response was empty.");
    }
}
