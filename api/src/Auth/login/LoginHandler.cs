
using api.src.Auth.Jwt.Interfaces;
using api.src.Auth.Login.DTOs;
using api.src.Auth.Password;
using domain.src.Entities;
using infrastructure.src.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.src.Auth.Login;

public class LoginHandler(
    ApplicationDbContext dbContext,
    IPasswordHasherService passwordHasher,
    IJwtTokenService jwtTokenService)
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration =
        TimeSpan.FromMinutes(15);

    public async Task<LoginResponse> HandleAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();

        var user = await dbContext.Users
            .SingleOrDefaultAsync(
                u => u.NormalizedEmail == normalizedEmail,
                cancellationToken);

        // Return the same error for unknown and inactive accounts.
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var now = DateTimeOffset.UtcNow;

        // Check whether the account is currently locked.
        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > now)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        // Verify the supplied password against the stored hash.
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

        // Reset failed login information after successful authentication.
        user.AccessFailedCount = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = now;

        var token = jwtTokenService.GenerateAccessToken(user);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            AccessToken = token.AccessToken,
            TokenType = token.TokenType,
            ExpiresAt = token.ExpiresAt
        };
    }
}
