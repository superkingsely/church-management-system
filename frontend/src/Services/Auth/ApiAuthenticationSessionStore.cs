using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Caching.Distributed;

namespace frontend.src.Services.Auth;

public class ApiAuthenticationSessionStore(
    IDistributedCache cache,
    IDataProtectionProvider dataProtectionProvider)
    : IApiAuthenticationSessionStore
{
    private readonly IDataProtector _protector =
        dataProtectionProvider.CreateProtector(
            "CJ.CMS.ApiAuthenticationSession.v1");

    private static readonly TimeSpan SessionLifetime =
        TimeSpan.FromHours(8);

    public async Task<string> StoreAsync(
        ApiAuthenticationSession session,
        CancellationToken cancellationToken = default)
    {
        var sessionId = Guid.NewGuid().ToString("N");

        var serializedSession = JsonSerializer.Serialize(session);

        var protectedSession = _protector.Protect(serializedSession);

        await cache.SetStringAsync(
            GetCacheKey(sessionId),
            protectedSession,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = SessionLifetime
            },
            cancellationToken);

        return sessionId;
    }

    public async Task<ApiAuthenticationSession?> GetAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParseExact(sessionId, "N", out _))
            return null;

        var cacheKey = GetCacheKey(sessionId);

        var protectedSession = await cache.GetStringAsync(
            cacheKey,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(protectedSession))
            return null;

        try
        {
            var serializedSession = _protector.Unprotect(
                protectedSession);

            return JsonSerializer.Deserialize<ApiAuthenticationSession>(
                serializedSession);
        }
        catch (CryptographicException)
        {
            await cache.RemoveAsync(cacheKey, cancellationToken);
            return null;
        }
        catch (JsonException)
        {
            await cache.RemoveAsync(cacheKey, cancellationToken);
            return null;
        }
    }

    public Task RemoveAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParseExact(sessionId, "N", out _))
            return Task.CompletedTask;

        return cache.RemoveAsync(
            GetCacheKey(sessionId),
            cancellationToken);
    }

    private static string GetCacheKey(string sessionId)
    {
        return $"cj-cms:auth-session:{sessionId}";
    }
}