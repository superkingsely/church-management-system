
using api.src.Features.Users.Services;
using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.ActivateChurch;

public class ActivateChurchHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task HandleAsync(
        Guid userId,
        Guid churchId,
        CancellationToken cancellationToken = default)
    {
        // 1. Only SuperAdmin can approve a headquarters.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            userId,
            cancellationToken);

        if (!isSuperAdmin)
        {
            throw new UnauthorizedAccessException(
                "Only a SuperAdmin can activate a headquarters.");
        }

        // 2. Load the headquarters.
        var church = await context.Churches
            .SingleOrDefaultAsync(
                c => c.Id == churchId,
                cancellationToken);

        if (church is null)
        {
            throw new KeyNotFoundException("Church was not found.");
        }

        // 3. This endpoint only activates headquarters.
        if (church.ParentChurchId != null)
        {
            throw new InvalidOperationException(
                "Only a headquarters church can be activated through this endpoint.");
        }

        // 4. Only pending headquarters can be activated.
        if (church.Status != ChurchStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Only Pending churches can be activated. Current status: {church.Status}.");
        }

        // 5. Find the founding administrator's membership.
        var foundingMembership = await context.UserChurches
            .Include(uc => uc.User)
            .SingleOrDefaultAsync(
                uc => uc.ChurchId == churchId
                    && uc.IsFoundingAdmin,
                cancellationToken);

        if (foundingMembership is null)
        {
            throw new InvalidOperationException(
                "The founding administrator's membership could not be found.");
        }

        // 6. Ensure the founder's account is active.
        if (!foundingMembership.User.IsActive)
        {
            throw new InvalidOperationException(
                "The founding administrator's account is inactive.");
        }

        // 7. Ensure the founding membership is pending.
        if (foundingMembership.Status != MembershipStatus.Pending)
        {
            throw new InvalidOperationException(
                "The founding administrator's membership is not pending.");
        }

        // 8. Find the active CHURCH_ADMIN system role.
        var churchAdminRole = await context.Roles
            .SingleOrDefaultAsync(
                r => r.Code == RoleCodes.ChurchAdmin
                    && r.IsActive,
                cancellationToken);

        if (churchAdminRole is null)
        {
            throw new InvalidOperationException(
                "The CHURCH_ADMIN role is missing or inactive.");
        }

        // 9. Prevent duplicate role assignment.
        var roleAlreadyAssigned = await context.UserRoles
            .AnyAsync(
                ur => ur.UserId == foundingMembership.UserId
                    && ur.RoleId == churchAdminRole.Id
                    && ur.ChurchId == churchId,
                cancellationToken);

        if (roleAlreadyAssigned)
        {
            throw new InvalidOperationException(
                "The founding administrator already has the CHURCH_ADMIN role for this headquarters.");
        }

        // 10. Activate the headquarters.
        church.Status = ChurchStatus.Active;
        church.ActivatedAt = DateTimeOffset.UtcNow;

        // 11. Activate the founding administrator's membership.
        foundingMembership.Status = MembershipStatus.Active;
        foundingMembership.JoinedAt = DateTimeOffset.UtcNow;
        foundingMembership.LeftAt = null;

        // 12. Assign CHURCH_ADMIN to this headquarters only.
        context.UserRoles.Add(new domain.src.Entities.UserRole
        {
            UserId = foundingMembership.UserId,
            RoleId = churchAdminRole.Id,
            ChurchId = churchId
        });

        // 13. Persist all changes together.
        await context.SaveChangesAsync(cancellationToken);
    }
}
