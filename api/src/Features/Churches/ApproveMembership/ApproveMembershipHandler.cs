
using api.src.Features.Churches.ApproveMembership.DTOs;
using api.src.Features.Users.Services;
using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.ApproveMembership;

public class ApproveMembershipHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<ApproveMembershipResponse> HandleAsync(
        Guid membershipId,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        // 1. Find the pending membership.
        var membership = await context.UserChurches
            .Include(uc => uc.User)
            .Include(uc => uc.Church)
            .FirstOrDefaultAsync(
                uc => uc.Id == membershipId,
                cancellationToken);

        if (membership is null)
            throw new KeyNotFoundException(
                "The membership request was not found.");

        if (membership.Status != MembershipStatus.Pending)
            throw new InvalidOperationException(
                "Only pending membership requests can be approved.");

        // 2. Check whether the current user is a Super Admin.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            currentUserId,
            cancellationToken);

        // 3. Otherwise, require Church Admin access to this exact church.
        if (!isSuperAdmin)
        {
            var isChurchAdmin = await authorizationService.HasChurchRoleAsync(
                currentUserId,
                membership.ChurchId,
                RoleCodes.ChurchAdmin,
                cancellationToken);

            if (!isChurchAdmin)
                throw new UnauthorizedAccessException(
                    "You are not authorized to approve memberships for this church.");
        }

        // 4. Find the active Church Member role.
        var memberRole = await context.Roles
            .FirstOrDefaultAsync(
                r => r.Code == RoleCodes.ChurchMember && r.IsActive,
                cancellationToken);

        if (memberRole is null)
            throw new InvalidOperationException(
                "The Church Member role is not configured or is inactive.");

        // 5. Check whether this role has already been assigned.
        var roleAlreadyAssigned = await context.UserRoles
            .AnyAsync(
                ur =>
                    ur.UserId == membership.UserId &&
                    ur.RoleId == memberRole.Id &&
                    ur.ChurchId == membership.ChurchId,
                cancellationToken);

        if (roleAlreadyAssigned)
            throw new InvalidOperationException(
                "This user already has the Church Member role for this church.");

        // 6. Activate the membership.
        var joinedAt = DateTimeOffset.UtcNow;

        membership.Status = MembershipStatus.Active;
        membership.JoinedAt = joinedAt;
        membership.LeftAt = null;

        // 7. Assign the Church Member role to this church only.
        context.UserRoles.Add(new domain.src.Entities.UserRole
        {
            UserId = membership.UserId,
            RoleId = memberRole.Id,
            ChurchId = membership.ChurchId
        });

        // 8. Save both changes together.
        await context.SaveChangesAsync(cancellationToken);

        // 9. Return the approval result.
        return new ApproveMembershipResponse
        {
            MembershipId = membership.Id,
            UserId = membership.UserId,
            FullName = $"{membership.User.FirstName} {membership.User.LastName}",
            Email = membership.User.Email,
            ChurchId = membership.ChurchId,
            ChurchName = membership.Church.Name,
            MembershipStatus = membership.Status,
            JoinedAt = membership.JoinedAt,
            AssignedRole = RoleCodes.ChurchMember,
            Message = "Membership approved successfully."
        };
    }
}
