
using api.src.Features.Churches.GetPendingMemberships.DTOs;
using api.src.Features.Users.Services;
using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.GetPendingMemberships;

public class GetPendingMembershipsHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<List<GetPendingMembershipsResponse>> HandleAsync(
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        // 1. Check whether the current user is a Super Admin.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            currentUserId,
            cancellationToken);

        // 2. Start with pending membership requests.
        var query = context.UserChurches
            .AsNoTracking()
            .Where(uc => uc.Status == MembershipStatus.Pending);

        // 3. Restrict non-Super Admin users to churches
        // where they are active Church Admins.
        if (!isSuperAdmin)
        {
            var authorizedChurchIds = context.UserRoles
                .Where(ur =>
                    ur.UserId == currentUserId &&
                    ur.ChurchId != null &&
                    ur.User.IsActive &&
                    ur.Role.IsActive &&
                    ur.Role.Code == RoleCodes.ChurchAdmin &&
                    ur.User.ChurchMemberships.Any(uc =>
                        uc.ChurchId == ur.ChurchId &&
                        uc.Status == MembershipStatus.Active &&
                        uc.Church.Status == ChurchStatus.Active))
                .Select(ur => ur.ChurchId!.Value);

            query = query.Where(uc =>
                authorizedChurchIds.Contains(uc.ChurchId));
        }

        // 4. Retrieve the pending requests.
        return await query
           .Select(uc => new GetPendingMembershipsResponse
           {
               MembershipId = uc.Id,
               UserId = uc.UserId,
               FirstName = uc.User.FirstName,
               LastName = uc.User.LastName,
               Email = uc.User.Email,
               PhoneNumber = uc.User.PhoneNumber,
               ChurchId = uc.ChurchId,
               ChurchName = uc.Church.Name,
               MembershipStatus = uc.Status,
               RequestedAt = uc.CreatedAt
           })
            .ToListAsync(cancellationToken);
    }
}
