
using api.src.Auth.Jwt.Interfaces;
using api.src.Auth.Login.DTOs;
using api.src.Auth.Password;
using api.src.Auth.RefreshTokens.Services;
using infrastructure.src.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.src.Auth.Login;

public class LoginHandler(
    ApplicationDbContext dbContext,
    IPasswordHasherService passwordHasher,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService)
{
    private const int MaxFailedAttempts = 5;

    private static readonly TimeSpan LockoutDuration =
        TimeSpan.FromMinutes(15);

    public async Task<LoginResult> HandleAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        var user = await dbContext.Users.SingleOrDefaultAsync(
            u => u.NormalizedEmail == normalizedEmail,
            cancellationToken);

        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        var now = DateTimeOffset.UtcNow;

        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > now)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        var verificationResult = passwordHasher.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            user.AccessFailedCount++;

            if (user.AccessFailedCount >= MaxFailedAttempts)
            {
                user.LockoutEnd = now.Add(LockoutDuration);
                user.AccessFailedCount = 0;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        user.AccessFailedCount = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = now;

        var accessToken = jwtTokenService.GenerateAccessToken(user);

        var refreshToken = refreshTokenService.Create(user);

        dbContext.RefreshTokens.Add(refreshToken.Entity);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new LoginResult
        {
            Response = new LoginResponse
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                AccessToken = accessToken.AccessToken,
                TokenType = accessToken.TokenType,
                ExpiresAt = accessToken.ExpiresAt
            },

            RefreshToken = refreshToken.Token,

            RefreshTokenExpiresAt = refreshToken.Entity.ExpiresAt
        };
    }
}
