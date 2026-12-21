using api.src.Features.Users.Services;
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
        // Only SuperAdmin can activate a church.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            userId, cancellationToken);

        if (!isSuperAdmin)
            throw new UnauthorizedAccessException(
                "Only a SuperAdmin can activate a church.");

        var church = await context.Churches
            .SingleOrDefaultAsync(c => c.Id == churchId, cancellationToken);

        if (church is null)
            throw new KeyNotFoundException("Church was not found.");

        if (church.ParentChurchId != null)
            throw new InvalidOperationException(
                "Only a headquarters church can be activated through this endpoint.");

        if (church.Status != ChurchStatus.Pending)
            throw new InvalidOperationException(
                $"Only Pending churches can be activated. Current status: {church.Status}.");

        church.Status = ChurchStatus.Active;
        church.ActivatedAt = DateTimeOffset.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
    }
}