using domain.src.Entities;

namespace api.src.Auth.RefreshTokens.dtos;

public class RefreshTokenIssueResult
{
    public string Token { get; set; } = string.Empty;

    public RefreshToken Entity { get; set; } = null!;
}