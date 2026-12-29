using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using frontend.src.Models.Auth.Requests;
using frontend.src.Models.Auth.Responses;

namespace frontend.src.Services.Auth;

public class ApiAuthenticationClient(HttpClient httpClient)
{
    private const string RefreshCookieName = "cj_cms_refresh";

    public async Task<ApiAuthenticationSession> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/auth/login",
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var loginResponse = await response.Content
            .ReadFromJsonAsync<LoginResponse>(
                cancellationToken: cancellationToken);

        if (loginResponse is null)
        {
            throw new InvalidOperationException(
                "The API returned an empty login response.");
        }

        var refreshToken = ExtractRefreshToken(response);

        return new ApiAuthenticationSession
        {
            AccessToken = loginResponse.AccessToken,
            RefreshToken = refreshToken,
            ExpiresAt = loginResponse.ExpiresAt,
            User = loginResponse
        };
    }

    public async Task<ApiAuthenticationSession> RefreshAsync(
        ApiAuthenticationSession currentSession,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/auth/refresh");

        request.Headers.Add(
            "Cookie",
            $"{RefreshCookieName}={currentSession.RefreshToken}");

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "Your session has expired. Please log in again.");
        }

        response.EnsureSuccessStatusCode();

        var loginResponse = await response.Content
            .ReadFromJsonAsync<LoginResponse>(
                cancellationToken: cancellationToken);

        if (loginResponse is null)
        {
            throw new InvalidOperationException(
                "The API returned an empty refresh response.");
        }

        return new ApiAuthenticationSession
        {
            AccessToken = loginResponse.AccessToken,
            RefreshToken = ExtractRefreshToken(response),
            ExpiresAt = loginResponse.ExpiresAt,
            User = loginResponse
        };
    }

    public async Task<MeResponse> GetCurrentUserAsync(
        ApiAuthenticationSession session,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/auth/me");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                session.AccessToken);

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var currentUser = await response.Content
            .ReadFromJsonAsync<MeResponse>(
                cancellationToken: cancellationToken);

        return currentUser ?? throw new InvalidOperationException(
            "The API returned an empty user profile.");
    }

    public async Task LogoutAsync(
        ApiAuthenticationSession session,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "api/auth/logout");

        request.Headers.Add(
            "Cookie",
            $"{RefreshCookieName}={session.RefreshToken}");

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    private static string ExtractRefreshToken(
        HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues(
                "Set-Cookie",
                out var cookieHeaders))
        {
            throw new InvalidOperationException(
                "The API did not return a refresh-token cookie.");
        }

        foreach (var cookieHeader in cookieHeaders)
        {
            var cookie = cookieHeader.Split(';')[0];

            var separatorIndex = cookie.IndexOf('=');

            if (separatorIndex <= 0)
                continue;

            var cookieName = cookie[..separatorIndex];

            if (cookieName == RefreshCookieName)
            {
                var token = cookie[(separatorIndex + 1)..];

                if (!string.IsNullOrWhiteSpace(token))
                    return token;
            }
        }

        throw new InvalidOperationException(
            "The API refresh-token cookie was not found.");
    }
}