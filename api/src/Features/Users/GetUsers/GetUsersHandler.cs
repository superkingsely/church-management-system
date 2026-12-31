
using api.src.Features.Users.GetUsers.DTOs;
using domain.src.Entities;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Users.GetUsers;

public class GetUsersHandler(ApplicationDbContext context)
{
    public async Task<GetUsersListResponse> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await context.Users
            .AsNoTracking()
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

        // Sort after materialization to avoid SQLite DateTimeOffset
        // ordering translation issues.
        users = users
            .OrderByDescending(user => user.CreatedAt)
            .ToList();

        if (users.Count == 0)
        {
            return new GetUsersListResponse();
        }

        var userIds = users.Select(user => user.Id).ToList();

        // Load all memberships for the returned users.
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

        // Load all assigned roles for the returned users.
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
            Items = users
        };
    }
}
