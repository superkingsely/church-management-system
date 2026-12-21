using api.src.Features.Churches.GetChurches.DTOs;
using api.src.Features.Users.Services;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.GetChurches;

public class GetChurchesHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<List<GetChurchesResponse>> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            userId, cancellationToken);

        var query = context.Churches
            .AsNoTracking()
            .AsQueryable();

        if (!isSuperAdmin)
        {
            query = query.Where(church =>
                context.UserChurches.Any(membership =>
                    membership.UserId == userId &&
                    membership.ChurchId == church.Id &&
                    membership.Status == domain.src.Enums.MembershipStatus.Active &&
                    membership.User.IsActive));
        }

        return await query
            .OrderBy(church => church.ParentChurchId != null)
            .ThenBy(church => church.Name)
            .Select(church => new GetChurchesResponse
            {
                Id = church.Id,
                Name = church.Name,
                Slug = church.Slug,
                ParentChurchId = church.ParentChurchId,
                ParentChurchName = church.ParentChurch != null
                    ? church.ParentChurch.Name
                    : null,
                Status = church.Status,
                City = church.City,
                StateOrProvince = church.StateOrProvince,
                CreatedAt = church.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}