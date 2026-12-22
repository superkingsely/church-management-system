
using api.src.Auth.Password;
using api.src.Auth.Register.RegisterUser.DTOs;
using domain.src.Entities;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Auth.Register.RegisterUser;

public class RegisterUserHandler(
    ApplicationDbContext context,
    IPasswordHasherService passwordHasher)
{
    public async Task<RegisterUserResponse> HandleAsync(
        Guid churchId,
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Find the requested church or branch.
        var church = await context.Churches
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == churchId,
                cancellationToken);

        if (church is null)
        {
            throw new KeyNotFoundException(
                "The requested church or branch was not found.");
        }

        // 2. Only active churches can receive registrations.
        if (church.Status != ChurchStatus.Active)
        {
            throw new InvalidOperationException(
                "This church or branch is not currently accepting registrations.");
        }

        // 3. Normalize and check the email address.
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();

        var emailExists = await context.Users
            .AnyAsync(
                u => u.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "An account with this email already exists. Please log in instead.");
        }

        // 4. Create the user account.
        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            MiddleName = string.IsNullOrWhiteSpace(request.MiddleName)
                ? null
                : request.MiddleName.Trim(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim()
        };

        // 5. Hash the password.
        user.PasswordHash = passwordHasher.HashPassword(
            user,
            request.Password);

        // 6. Create a pending church membership.
        var membership = new UserChurch
        {
            UserId = user.Id,
            User = user,
            ChurchId = church.Id,
            Church = church,
            Status = MembershipStatus.Pending,
            JoinedAt = null,
            LeftAt = null,
            IsDefaultChurch = true
        };

        // 7. Save the account and membership together.
        context.Users.Add(user);
        context.UserChurches.Add(membership);

        await context.SaveChangesAsync(cancellationToken);

        // 8. Return safe registration information.
        return new RegisterUserResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            ChurchId = church.Id,
            ChurchName = church.Name,
            MembershipStatus = membership.Status,
            CreatedAt = user.CreatedAt,
            Message = "Registration successful. Your church membership is awaiting approval."
        };
    }
}
