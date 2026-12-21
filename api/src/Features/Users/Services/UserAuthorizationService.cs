using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Users.Services;

public class UserAuthorizationService(
    ApplicationDbContext context) : IUserAuthorizationService
{
    public async Task<bool> IsSuperAdminAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await context.UserRoles
            .AsNoTracking()
            .AnyAsync(ur =>
                ur.UserId == userId &&
                ur.ChurchId == null &&
                ur.User.IsActive &&
                ur.Role.IsActive &&
                ur.Role.Code == RoleCodes.SuperAdmin,
                cancellationToken);
    }

    public async Task<bool> IsActiveChurchMemberAsync(
        Guid userId,
        Guid churchId,
        CancellationToken cancellationToken = default)
    {
        return await context.UserChurches
            .AsNoTracking()
            .AnyAsync(uc =>
                uc.UserId == userId &&
                uc.ChurchId == churchId &&
                uc.User.IsActive &&
                uc.Status == MembershipStatus.Active &&
                uc.Church.Status == ChurchStatus.Active,
                cancellationToken);
    }

    public async Task<bool> HasChurchRoleAsync(
        Guid userId,
        Guid churchId,
        string roleCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(roleCode))
            return false;

        if (!await IsActiveChurchMemberAsync(
                userId, churchId, cancellationToken))
            return false;

        return await context.UserRoles
            .AsNoTracking()
            .AnyAsync(ur =>
                ur.UserId == userId &&
                ur.ChurchId == churchId &&
                ur.User.IsActive &&
                ur.Role.IsActive &&
                ur.Role.Code == roleCode,
                cancellationToken);
    }

    public async Task<bool> CanAccessChurchAsync(
        Guid userId,
        Guid churchId,
        CancellationToken cancellationToken = default)
    {
        var churchExists = await context.Churches
            .AsNoTracking()
            .AnyAsync(c => c.Id == churchId, cancellationToken);

        if (!churchExists)
            return false;

        if (await IsSuperAdminAsync(userId, cancellationToken))
            return true;

        return await IsActiveChurchMemberAsync(
            userId, churchId, cancellationToken);
    }

    public async Task<bool> CanCreateBranchAsync(
        Guid userId,
        Guid parentChurchId,
        CancellationToken cancellationToken = default)
    {
        // The parent must exist, be active, and be a headquarters.
        var parentChurch = await context.Churches
            .AsNoTracking()
            .Where(c => c.Id == parentChurchId)
            .Select(c => new
            {
                c.ParentChurchId,
                c.Status
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (parentChurch is null)
            return false;

        // Branches cannot create other branches.
        if (parentChurch.ParentChurchId != null)
            return false;

        if (parentChurch.Status != ChurchStatus.Active)
            return false;

        // Platform Super Admin can manage active headquarters.
        if (await IsSuperAdminAsync(userId, cancellationToken))
            return true;

        // Other users must be active members and Church Admins
        // of this exact headquarters.
        return await HasChurchRoleAsync(
            userId,
            parentChurchId,
            RoleCodes.ChurchAdmin,
            cancellationToken);
    }
}