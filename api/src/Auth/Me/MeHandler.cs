using api.src.Auth.Me.DTOs;
using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Auth.Me;

public class MeHandler(
    ApplicationDbContext dbContext,
    ICurrentUserService currentUserService)
{
    public async Task<MeResponse> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;

        if (!userId.HasValue)
            throw new UnauthorizedAccessException("Authentication is required.");

        var user = await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId.Value && u.IsActive)
            .Select(u => new MeUserResponse
            {
                UserId = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                MiddleName = u.MiddleName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                ProfilePictureUrl = u.ProfilePictureUrl
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (user is null)
            throw new UnauthorizedAccessException("The user account is unavailable.");

        // Retrieve active platform-level role assignments.
        var platformRoles = await dbContext.UserRoles
            .AsNoTracking()
            .Where(ur =>
                ur.UserId == userId.Value &&
                ur.ChurchId == null &&
                ur.Role.IsActive)
            .Select(ur => new RoleResponse
            {
                RoleId = ur.RoleId,
                RoleName = ur.Role.Name,
                RoleCode = ur.Role.Code,
                Description = ur.Role.Description
            })
            .ToListAsync(cancellationToken);

        var isSuperAdmin = platformRoles.Any(
            role => role.RoleCode == RoleCodes.SuperAdmin);

        // Retrieve all active role definitions assigned to this user.
        // Church-specific roles are grouped by ChurchId below.
        var assignedRoles = await dbContext.UserRoles
            .AsNoTracking()
            .Where(ur =>
                ur.UserId == userId.Value &&
                ur.Role.IsActive)
            .Select(ur => new
            {
                ur.ChurchId,
                Role = new RoleResponse
                {
                    RoleId = ur.RoleId,
                    RoleName = ur.Role.Name,
                    RoleCode = ur.Role.Code,
                    Description = ur.Role.Description
                }
            })
            .ToListAsync(cancellationToken);

        // Retrieve the user's church memberships and hierarchy information.
        var memberships = await dbContext.UserChurches
            .AsNoTracking()
            .Where(uc => uc.UserId == userId.Value)
            .Select(uc => new
            {
                MembershipId = uc.Id,
                uc.ChurchId,
                ChurchName = uc.Church.Name,
                ChurchSlug = uc.Church.Slug,
                uc.Church.ParentChurchId,
                ParentChurchName = uc.Church.ParentChurch != null
                    ? uc.Church.ParentChurch.Name
                    : null,
                ChurchStatus = uc.Church.Status,
                MembershipStatus = uc.Status,
                uc.IsDefaultChurch,
                uc.IsFoundingAdmin
            })
            .ToListAsync(cancellationToken);

        var churchMembershipItems = memberships
            .Select(membership =>
            {
                var roles = assignedRoles
                    .Where(role => role.ChurchId == membership.ChurchId)
                    .Select(role => role.Role)
                    .ToList();

                var canAccessChurch =
                    isSuperAdmin ||
                    (membership.MembershipStatus == MembershipStatus.Active &&
                     membership.ChurchStatus == ChurchStatus.Active);

                return new ChurchMembershipResponse
                {
                    MembershipId = membership.MembershipId,
                    ChurchId = membership.ChurchId,
                    ChurchName = membership.ChurchName,
                    ChurchSlug = membership.ChurchSlug,
                    ParentChurchId = membership.ParentChurchId,
                    ParentChurchName = membership.ParentChurchName,
                    ChurchStatus = membership.ChurchStatus.ToString(),
                    MembershipStatus = membership.MembershipStatus.ToString(),
                    IsDefaultChurch = membership.IsDefaultChurch,
                    IsFoundingAdmin = membership.IsFoundingAdmin,
                    CanAccessChurch = canAccessChurch,
                    Roles = new CollectionResponse<RoleResponse>
                    {
                        Count = roles.Count,
                        Items = roles
                    }
                };
            })
            .ToList();

        var defaultMembership = churchMembershipItems
            .FirstOrDefault(membership =>
                membership.IsDefaultChurch &&
                membership.CanAccessChurch);

        return new MeResponse
        {
            User = user,

            Authorization = new MeAuthorizationResponse
            {
                IsSuperAdmin = isSuperAdmin,
                PlatformRoles = new CollectionResponse<RoleResponse>
                {
                    Count = platformRoles.Count,
                    Items = platformRoles
                }
            },

            DefaultChurch = defaultMembership is null
                ? null
                : new DefaultChurchResponse
                {
                    ChurchId = defaultMembership.ChurchId,
                    ChurchName = defaultMembership.ChurchName,
                    Slug = defaultMembership.ChurchSlug
                },

            ChurchMemberships = new CollectionResponse<ChurchMembershipResponse>
            {
                Count = churchMembershipItems.Count,
                Items = churchMembershipItems
            }
        };
    }
}
