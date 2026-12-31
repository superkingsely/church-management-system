
using api.src.Features.Churches.GetPendingChurches.DTOs;
using api.src.Features.Users.Services;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.GetPendingChurches;

public class GetPendingChurchesHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<List<GetPendingChurchesResponse>> HandleAsync(
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        // Only Super Administrators can view platform registrations.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            currentUserId,
            cancellationToken);

        if (!isSuperAdmin)
        {
            throw new UnauthorizedAccessException(
                "Only Super Administrators can view pending church registrations.");
        }

        // Retrieve pending headquarters and their founding administrators.
        return await context.Churches
            .AsNoTracking()
            .Where(church =>
                church.ParentChurchId == null &&
                church.Status == ChurchStatus.Pending)
            .Select(church => new GetPendingChurchesResponse
            {
                ChurchId = church.Id,
                ChurchName = church.Name,
                Slug = church.Slug,
                RegistrationNumber = church.RegistrationNumber,
                Description = church.Description,

                ChurchEmail = church.Email,
                ChurchPhoneNumber = church.PhoneNumber,
                Website = church.Website,

                AddressLine1 = church.AddressLine1,
                AddressLine2 = church.AddressLine2,
                City = church.City,
                StateOrProvince = church.StateOrProvince,
                PostalCode = church.PostalCode,

                CountryCode = church.CountryCode,
                TimeZone = church.TimeZone,
                CurrencyCode = church.CurrencyCode,

                ChurchStatus = church.Status.ToString(),
                RegisteredAt = church.CreatedAt,

                FoundingAdministrator = church.Members
                    .Where(membership => membership.IsFoundingAdmin)
                    .Select(membership => new FoundingAdministratorResponse
                    {
                        UserId = membership.UserId,
                        FirstName = membership.User.FirstName,
                        LastName = membership.User.LastName,
                        MiddleName = membership.User.MiddleName,
                        Email = membership.User.Email,
                        PhoneNumber = membership.User.PhoneNumber,
                        MembershipStatus = membership.Status.ToString()
                    })
                    .FirstOrDefault()!
            })
            .ToListAsync(cancellationToken);
            // .OrderBy(church => church.RegisteredAt)
    }
}
