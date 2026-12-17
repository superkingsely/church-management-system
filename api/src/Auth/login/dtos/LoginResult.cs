
namespace api.src.Auth.Login.DTOs;

public class LoginResult
{
    public LoginResponse Response { get; set; } = null!;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTimeOffset RefreshTokenExpiresAt { get; set; }
}
