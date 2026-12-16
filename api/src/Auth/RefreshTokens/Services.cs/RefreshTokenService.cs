using System.Security.Cryptography;
using System.Text;
using api.src.Auth.RefreshTokens.dtos;
using domain.src.Entities;

namespace api.src.Auth.RefreshTokens.Services;

public class RefreshTokenService : IRefreshTokenService
{
    private const int RefreshTokenExpirationDays = 7;

    public string GenerateToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public string HashToken(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);

        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }

    public RefreshTokenIssueResult Create(
        User user,
        Guid? tokenFamilyId = null)
    {
        var rawToken = GenerateToken();

        var now = DateTimeOffset.UtcNow;

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawToken),
            TokenFamilyId = tokenFamilyId ?? Guid.NewGuid(),
            ExpiresAt = now.AddDays(RefreshTokenExpirationDays)
        };

        return new RefreshTokenIssueResult
        {
            Token = rawToken,
            Entity = refreshToken
        };
    }
}