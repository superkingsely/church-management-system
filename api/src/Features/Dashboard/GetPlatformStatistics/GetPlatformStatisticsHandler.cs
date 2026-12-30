
using api.src.Features.Dashboard.GetPlatformStatistics.DTOs;
using api.src.Features.Users.Services;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Dashboard.GetPlatformStatistics;

public class GetPlatformStatisticsHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<GetPlatformStatisticsResponse> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            userId,
            cancellationToken);

        if (!isSuperAdmin)
        {
            throw new UnauthorizedAccessException(
                "Only Super Admins can view platform statistics.");
        }

        var churchStatistics = context.Churches
            .AsNoTracking()
            .GroupBy(church => 1)
            .Select(group => new
            {
                TotalChurches = group.Count(),

                TotalHeadquarters = group.Count(
                    church => church.ParentChurchId == null),

                TotalBranches = group.Count(
                    church => church.ParentChurchId != null),

                ActiveChurches = group.Count(
                    church => church.Status == ChurchStatus.Active),

                PendingChurches = group.Count(
                    church => church.Status == ChurchStatus.Pending),

                SuspendedChurches = group.Count(
                    church => church.Status == ChurchStatus.Suspended),

                ArchivedChurches = group.Count(
                    church => church.Status == ChurchStatus.Archived)
            });

        var churchTotals = await churchStatistics
            .SingleOrDefaultAsync(cancellationToken);

        var userStatistics = context.Users
            .AsNoTracking()
            .GroupBy(user => 1)
            .Select(group => new
            {
                TotalUsers = group.Count(),

                ActiveUsers = group.Count(
                    user => user.IsActive),

                InactiveUsers = group.Count(
                    user => !user.IsActive)
            });

        var userTotals = await userStatistics
            .SingleOrDefaultAsync(cancellationToken);

        return new GetPlatformStatisticsResponse
        {
            TotalChurches = churchTotals?.TotalChurches ?? 0,
            TotalHeadquarters = churchTotals?.TotalHeadquarters ?? 0,
            TotalBranches = churchTotals?.TotalBranches ?? 0,

            ActiveChurches = churchTotals?.ActiveChurches ?? 0,
            PendingChurches = churchTotals?.PendingChurches ?? 0,
            SuspendedChurches = churchTotals?.SuspendedChurches ?? 0,
            ArchivedChurches = churchTotals?.ArchivedChurches ?? 0,

            TotalUsers = userTotals?.TotalUsers ?? 0,
            ActiveUsers = userTotals?.ActiveUsers ?? 0,
            InactiveUsers = userTotals?.InactiveUsers ?? 0
        };
    }
}
