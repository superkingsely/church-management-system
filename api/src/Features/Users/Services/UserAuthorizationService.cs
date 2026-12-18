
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
        // First verify that the church actually exists.
        var churchExists = await context.Churches
            .AsNoTracking()
            .AnyAsync(c => c.Id == churchId, cancellationToken);

        if (!churchExists)
            return false;

        // Super Admin can access existing churches for platform
        // administration, including suspended or archived churches.
        if (await IsSuperAdminAsync(userId, cancellationToken))
            return true;

        // Ordinary users require an active membership
        // in an active church.
        return await IsActiveChurchMemberAsync(
            userId, churchId, cancellationToken);
    }
}
