using frontend.src.Models.Auth.Responses;

namespace frontend.src.Services.Auth;

public class ApiAuthenticationSession
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; set; }

    public LoginResponse User { get; set; } = new();
}