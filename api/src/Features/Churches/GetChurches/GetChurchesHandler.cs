
using api.src.Features.Churches.GetChurches.DTOs;
using api.src.Features.Users.Services;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.GetChurches;

public class GetChurchesHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<GetChurchesListResponse> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var isSuperAdmin =
            await authorizationService.IsSuperAdminAsync(
                userId,
                cancellationToken);

        var query = context.Churches
            .AsNoTracking()
            .AsQueryable();

        if (!isSuperAdmin)
        {
            query = query.Where(church =>
                context.UserChurches.Any(membership =>
                    membership.UserId == userId &&
                    membership.ChurchId == church.Id &&
                    membership.Status == MembershipStatus.Active &&
                    membership.User.IsActive));
        }

        var churches = await query
            .Select(church => new GetChurchesResponse
            {
                Id = church.Id,
                Name = church.Name,
                Slug = church.Slug,
                ParentChurchId = church.ParentChurchId,
                ParentChurchName = church.ParentChurch != null
                    ? church.ParentChurch.Name
                    : null,
                IsHeadquarters = church.ParentChurchId == null,
                Status = church.Status,
                City = church.City,
                StateOrProvince = church.StateOrProvince,
                CreatedAt = church.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Sort after materialization to avoid SQLite
        // DateTimeOffset ordering limitations.
        churches = churches
            .OrderBy(church => church.Name)
            .ToList();

        var churchesById = churches.ToDictionary(
            church => church.Id);

        // Attach each branch to its accessible headquarters.
        foreach (var church in churches)
        {
            if (church.ParentChurchId is null)
                continue;

            if (churchesById.TryGetValue(
                church.ParentChurchId.Value,
                out var parentChurch))
            {
                parentChurch.Branches.Add(church);
            }
        }

        // Return headquarters and any accessible branches.
        // If a user's parent church is not accessible, the
        // branch remains a top-level result without exposing
        // the parent's details.
        var items = churches
            .Where(church =>
                church.ParentChurchId is null ||
                !churchesById.ContainsKey(
                    church.ParentChurchId.Value))
            .ToList();

        return new GetChurchesListResponse
        {
            Count = items.Count,
            Items = items
        };
    }
}
