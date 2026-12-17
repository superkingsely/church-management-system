
using System.Data;
using api.src.Auth.Jwt.Interfaces;
using api.src.Auth.Login.DTOs;
using api.src.Auth.RefreshTokens.Services;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Auth.RefreshTokens.handler;

public class RefreshTokenHandler(
    ApplicationDbContext dbContext,
    IRefreshTokenService refreshTokenService,
    IJwtTokenService jwtTokenService)
{
    public async Task<LoginResult> HandleAsync(
        string? rawRefreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            throw new UnauthorizedAccessException(
                "Refresh token is missing.");
        }

        var tokenHash = refreshTokenService.HashToken(rawRefreshToken);

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var storedToken = await dbContext.RefreshTokens
            .Include(rt => rt.User)
            .SingleOrDefaultAsync(
                rt => rt.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null)
        {
            throw new UnauthorizedAccessException(
                "Invalid refresh token.");
        }

        var now = DateTimeOffset.UtcNow;

        // A revoked token is being reused.
        // Revoke every active token belonging to its family.
        if (storedToken.RevokedAt.HasValue)
        {
            await RevokeTokenFamilyAsync(
                storedToken.TokenFamilyId,
                now,
                cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            throw new UnauthorizedAccessException(
                "Refresh token reuse detected. Please log in again.");
        }

        // Expired token.
        if (storedToken.ExpiresAt <= now)
        {
            await RevokeTokenFamilyAsync(
                storedToken.TokenFamilyId,
                now,
                cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            throw new UnauthorizedAccessException(
                "Refresh token has expired.");
        }

        // Inactive user.
        if (!storedToken.User.IsActive)
        {
            await RevokeTokenFamilyAsync(
                storedToken.TokenFamilyId,
                now,
                cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            throw new UnauthorizedAccessException(
                "Your account is inactive.");
        }

        // Generate a replacement within the same token family.
        var newRefreshToken = refreshTokenService.Create(
            storedToken.User,
            storedToken.TokenFamilyId);

        // Revoke the old token and link it to its replacement.
        storedToken.RevokedAt = now;
        storedToken.ReplacedByTokenHash =
            newRefreshToken.Entity.TokenHash;

        // Save the new refresh token.
        dbContext.RefreshTokens.Add(newRefreshToken.Entity);

        // Generate a new access token.
        var accessToken = jwtTokenService.GenerateAccessToken(
            storedToken.User);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new LoginResult
        {
            Response = new LoginResponse
            {
                UserId = storedToken.User.Id,
                FirstName = storedToken.User.FirstName,
                LastName = storedToken.User.LastName,
                Email = storedToken.User.Email,
                AccessToken = accessToken.AccessToken,
                TokenType = accessToken.TokenType,
                ExpiresAt = accessToken.ExpiresAt
            },

            RefreshToken = newRefreshToken.Token,

            RefreshTokenExpiresAt = newRefreshToken.Entity.ExpiresAt
        };
    }

    private async Task RevokeTokenFamilyAsync(
        Guid tokenFamilyId,
        DateTimeOffset revokedAt,
        CancellationToken cancellationToken)
    {
        var familyTokens = await dbContext.RefreshTokens
            .Where(rt =>
                rt.TokenFamilyId == tokenFamilyId &&
                rt.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in familyTokens)
        {
            token.RevokedAt = revokedAt;
        }
    }



    public async Task RevokeAsync(
        string? rawRefreshToken,
        CancellationToken cancellationToken)
    {
        // Nothing to revoke if the cookie is missing.
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            return;

        // Hash the raw token before searching the database.
        var tokenHash = refreshTokenService.HashToken(rawRefreshToken);

        var storedToken = await dbContext.RefreshTokens
            .SingleOrDefaultAsync(
                rt => rt.TokenHash == tokenHash,
                cancellationToken);

        // The token may already be invalid or unknown.
        if (storedToken is null)
            return;

        // Revoke only if it is still active.
        if (!storedToken.RevokedAt.HasValue)
        {
            storedToken.RevokedAt = DateTimeOffset.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }


    

}
