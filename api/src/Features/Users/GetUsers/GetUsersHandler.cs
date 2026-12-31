
using api.src.Features.Users.GetUsers.DTOs;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Users.GetUsers;

public class GetUsersHandler(ApplicationDbContext context)
{
    private const int DefaultPageSize = 10;
    private const int MaximumPageSize = 100;

    public async Task<GetUsersListResponse> HandleAsync(
        int page = 1,
        int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        // Validate pagination values.
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaximumPageSize);

        // Count all users before applying pagination.
        var totalCount = await context.Users
            .AsNoTracking()
            .CountAsync(cancellationToken);

        if (totalCount == 0)
        {
            return new GetUsersListResponse
            {
                Count = 0,
                TotalCount = 0,
                Page = page,
                PageSize = pageSize,
                Items = []
            };
        }

        // Retrieve only users belonging to the requested page.
        var users = await context.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreatedAt)
            .ThenBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new GetUserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                FullName = user.FirstName + " " +
                           (user.MiddleName == null
                               ? ""
                               : user.MiddleName + " ") +
                           user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                IsActive = user.IsActive,
                IsEmailVerified = user.EmailVerifiedAt != null,
                EmailVerifiedAt = user.EmailVerifiedAt,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var userIds = users.Select(user => user.Id).ToList();

        // Load memberships belonging only to the returned users.
        var memberships = await context.UserChurches
            .AsNoTracking()
            .Where(membership => userIds.Contains(membership.UserId))
            .Select(membership => new
            {
                membership.UserId,
                Response = new UserMembershipResponse
                {
                    MembershipId = membership.Id,
                    ChurchId = membership.ChurchId,
                    ChurchName = membership.Church.Name,
                    ParentChurchId = membership.Church.ParentChurchId,
                    ParentChurchName = membership.Church.ParentChurch != null
                        ? membership.Church.ParentChurch.Name
                        : null,
                    MembershipStatus = membership.Status.ToString(),
                    IsDefaultChurch = membership.IsDefaultChurch,
                    IsFoundingAdmin = membership.IsFoundingAdmin,
                    JoinedAt = membership.JoinedAt
                }
            })
            .ToListAsync(cancellationToken);

        // Load roles belonging only to the returned users.
        var roles = await context.UserRoles
            .AsNoTracking()
            .Where(userRole => userIds.Contains(userRole.UserId))
            .Select(userRole => new
            {
                userRole.UserId,
                Response = new UserRoleResponse
                {
                    RoleId = userRole.RoleId,
                    RoleName = userRole.Role.Name,
                    RoleCode = userRole.Role.Code,
                    ChurchId = userRole.ChurchId,
                    ChurchName = userRole.Church != null
                        ? userRole.Church.Name
                        : null
                }
            })
            .ToListAsync(cancellationToken);

        // Group memberships and roles under their respective users.
        var membershipsByUser = memberships
            .GroupBy(item => item.UserId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.Response)
                    .OrderBy(item => item.ChurchName)
                    .ToList());

        var rolesByUser = roles
            .GroupBy(item => item.UserId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.Response)
                    .OrderBy(item => item.RoleName)
                    .ToList());

        foreach (var user in users)
        {
            if (membershipsByUser.TryGetValue(
                    user.Id,
                    out var userMemberships))
            {
                user.Memberships = new UserMembershipListResponse
                {
                    Count = userMemberships.Count,
                    Items = userMemberships
                };
            }

            if (rolesByUser.TryGetValue(user.Id, out var userRoles))
            {
                user.Roles = new UserRoleListResponse
                {
                    Count = userRoles.Count,
                    Items = userRoles
                };
            }
        }

        return new GetUsersListResponse
        {
            Count = users.Count,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            Items = users
        };
    }
}
