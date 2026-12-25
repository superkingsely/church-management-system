
using api.src.Features.Churches.GetActiveMembers.DTOs;
using api.src.Features.Users.Services;
using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.GetActiveMembers;

public class GetActiveMembersHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<List<GetActiveMembersResponse>> HandleAsync(
        Guid churchId,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        // 1. Check whether the current user is a Super Admin.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            currentUserId,
            cancellationToken);

        // 2. Only Super Admins or members with access to this church can continue.
        if (!isSuperAdmin)
        {
            var canAccessChurch = await authorizationService.CanAccessChurchAsync(
                currentUserId,
                churchId,
                cancellationToken);

            if (!canAccessChurch)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view members of this church.");
            }
        }

        // 3. Retrieve active memberships belonging to this church.
        return await context.UserChurches
            .AsNoTracking()
            .Where(uc =>
                uc.ChurchId == churchId &&
                uc.Status == MembershipStatus.Active)
            .Select(uc => new GetActiveMembersResponse
            {
                MembershipId = uc.Id,
                UserId = uc.UserId,
                FullName = uc.User.FirstName + " " + uc.User.LastName,
                Email = uc.User.Email,
                PhoneNumber = uc.User.PhoneNumber,
                ChurchId = uc.ChurchId,
                ChurchName = uc.Church.Name,
                MembershipStatus = uc.Status,
                JoinedAt = uc.JoinedAt
            })
            .ToListAsync(cancellationToken);
    }
}
