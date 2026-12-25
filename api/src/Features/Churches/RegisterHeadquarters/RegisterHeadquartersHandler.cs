
using api.src.Auth.Password;
using api.src.Features.Churches.RegisterHeadquarters.DTOs;
using domain.src.Entities;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.RegisterHeadquarters;

public class RegisterHeadquartersHandler(
    ApplicationDbContext context,
    IPasswordHasherService passwordHasher)
{
    public async Task<RegisterHeadquartersResponse> HandleAsync(
        RegisterHeadquartersRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate required church information.
        if (string.IsNullOrWhiteSpace(request.ChurchName))
            throw new ArgumentException("Church name is required.");

        if (string.IsNullOrWhiteSpace(request.Slug))
            throw new ArgumentException("Church slug is required.");

        // 2. Validate administrator information.
        if (string.IsNullOrWhiteSpace(request.AdminFirstName))
            throw new ArgumentException("Admin first name is required.");

        if (string.IsNullOrWhiteSpace(request.AdminLastName))
            throw new ArgumentException("Admin last name is required.");

        if (string.IsNullOrWhiteSpace(request.AdminEmail))
            throw new ArgumentException("Admin email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password is required.");

        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Passwords do not match.");

        // 3. Normalize church information.
        var churchName = request.ChurchName.Trim();
        var slug = request.Slug.Trim().ToLowerInvariant();

        // 4. Check whether the slug already exists.
        var slugExists = await context.Churches
            .AnyAsync(
                c => c.Slug == slug,
                cancellationToken);

        if (slugExists)
        {
            throw new InvalidOperationException(
                "A church with this slug already exists.");
        }

        // 5. Normalize and check administrator email.
        var adminEmail = request.AdminEmail.Trim();
        var normalizedEmail = adminEmail.ToUpperInvariant();

        var emailExists = await context.Users
            .AnyAsync(
                u => u.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "An account with this email already exists. Please log in instead.");
        }

        // 6. Create the headquarters.
        var church = new Church
        {
            Name = churchName,
            Slug = slug,

            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),

            Email = string.IsNullOrWhiteSpace(request.ChurchEmail)
                ? null
                : request.ChurchEmail.Trim(),

            PhoneNumber = string.IsNullOrWhiteSpace(request.ChurchPhoneNumber)
                ? null
                : request.ChurchPhoneNumber.Trim(),

            Website = string.IsNullOrWhiteSpace(request.Website)
                ? null
                : request.Website.Trim(),

            AddressLine1 = request.AddressLine1,
            AddressLine2 = request.AddressLine2,
            City = request.City,
            StateOrProvince = request.StateOrProvince,
            PostalCode = request.PostalCode,

            CountryCode = request.CountryCode.Trim().ToUpperInvariant(),
            TimeZone = request.TimeZone.Trim(),
            CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),

            // A headquarters has no parent church.
            ParentChurchId = null,

            // A newly registered headquarters requires approval.
            Status = ChurchStatus.Pending
        };

        // 7. Create the founding administrator's account.
        var admin = new User
        {
            FirstName = request.AdminFirstName.Trim(),
            LastName = request.AdminLastName.Trim(),

            MiddleName = string.IsNullOrWhiteSpace(request.AdminMiddleName)
                ? null
                : request.AdminMiddleName.Trim(),

            Email = adminEmail,
            NormalizedEmail = normalizedEmail,

            PhoneNumber = string.IsNullOrWhiteSpace(request.AdminPhoneNumber)
                ? null
                : request.AdminPhoneNumber.Trim()
        };

        // 8. Hash the administrator's password.
        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            request.Password);

        // 9. Create the founding administrator's membership.
        var membership = new UserChurch
        {
            UserId = admin.Id,
            ChurchId = church.Id,

            Status = MembershipStatus.Pending,

            JoinedAt = null,
            LeftAt = null,

            IsDefaultChurch = true,

            // Identifies this person as the headquarters founder.
            IsFoundingAdmin = true
        };

        // 10. Add all three entities.
        context.Churches.Add(church);
        context.Users.Add(admin);
        context.UserChurches.Add(membership);

        // 11. Save everything together.
        await context.SaveChangesAsync(cancellationToken);

        // 12. Return safe registration information.
        return new RegisterHeadquartersResponse
        {
            ChurchId = church.Id,
            ChurchName = church.Name,
            Slug = church.Slug,
            ChurchStatus = church.Status,

            AdminUserId = admin.Id,
            AdminFullName = $"{admin.FirstName} {admin.LastName}",
            AdminEmail = admin.Email,

            MembershipId = membership.Id,
            MembershipStatus = membership.Status,

            Message = "Headquarters registration submitted successfully. Your church is awaiting approval."
        };
    }
}
