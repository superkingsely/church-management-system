
using System.Data;
using System.Security.Cryptography;
using System.Text;
using api.src.Auth.Password;
using api.src.Features.Registration.RegisterSuperAdmin.DTOs;
using domain.src.Constants;
using domain.src.Entities;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Registration.RegisterSuperAdmin;

public class RegisterSuperAdminHandler(
    ApplicationDbContext context,
    IPasswordHasherService passwordHasher,
    IConfiguration configuration)
{
    public async Task<RegisterSuperAdminResponse> HandleAsync(
        RegisterSuperAdminRequest request,
        string? suppliedBootstrapSecret,
        CancellationToken cancellationToken = default)
    {
        // 1. Verify the bootstrap secret.
        var configuredSecret = configuration["Authentication:BootstrapSecret"];

        if (string.IsNullOrWhiteSpace(configuredSecret) ||
            string.IsNullOrWhiteSpace(suppliedBootstrapSecret))
        {
            throw new UnauthorizedAccessException(
                "Invalid bootstrap credentials.");
        }

        var expectedBytes = Encoding.UTF8.GetBytes(configuredSecret);
        var suppliedBytes = Encoding.UTF8.GetBytes(suppliedBootstrapSecret);

        if (expectedBytes.Length != suppliedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(
                expectedBytes, suppliedBytes))
        {
            throw new UnauthorizedAccessException(
                "Invalid bootstrap credentials.");
        }

        // 2. Start a transaction.
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);

        // 3. Find the Super Admin role.
        var superAdminRole = await context.Roles
            .FirstOrDefaultAsync(
                r => r.Code == RoleCodes.SuperAdmin && r.IsActive,
                cancellationToken);

        if (superAdminRole is null)
        {
            throw new InvalidOperationException(
                "The Super Admin role has not been configured.");
        }

        // 4. Prevent another initial Super Admin registration.
        var superAdminExists = await context.UserRoles
            .AnyAsync(
                ur => ur.RoleId == superAdminRole.Id &&
                      ur.ChurchId == null,
                cancellationToken);

        if (superAdminExists)
        {
            throw new InvalidOperationException(
                "A Super Admin account already exists.");
        }

        // 5. Normalize and check the email.
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        var emailExists = await context.Users
            .AnyAsync(
                u => u.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        // 6. Create the user.
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            NormalizedEmail = normalizedEmail
        };

        user.PasswordHash = passwordHasher.HashPassword(
            user,
            request.Password);

        // 7. Assign the platform-level role.
        var userRole = new UserRole
        {
            UserId = user.Id,
            User = user,
            RoleId = superAdminRole.Id,
            Role = superAdminRole,
            ChurchId = null
        };

        context.Users.Add(user);
        context.UserRoles.Add(userRole);

        // 8. Save both records together.
        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        // 9. Return safe user information.
        return new RegisterSuperAdminResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = superAdminRole.Code
        };
    }
}
