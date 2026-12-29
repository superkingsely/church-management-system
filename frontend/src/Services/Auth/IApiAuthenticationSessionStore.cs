using frontend.src.Services.Auth;

namespace frontend.src.Services.Auth;

public interface IApiAuthenticationSessionStore
{
    Task<string> StoreAsync(
        ApiAuthenticationSession session,
        CancellationToken cancellationToken = default);

    Task<ApiAuthenticationSession?> GetAsync(
        string sessionId,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(
        string sessionId,
        CancellationToken cancellationToken = default);
}