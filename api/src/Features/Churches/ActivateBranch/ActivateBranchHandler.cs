
using api.src.Features.Users.Services;
using domain.src.Constants;
using domain.src.Enums;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.ActivateBranch;

public class ActivateBranchHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task HandleAsync(
        Guid userId,
        Guid branchId,
        CancellationToken cancellationToken = default)
    {
        // Find the branch and its parent headquarters.
        var branch = await context.Churches
            .SingleOrDefaultAsync(c => c.Id == branchId, cancellationToken);

        if (branch is null)
            throw new KeyNotFoundException("Branch was not found.");

        // This endpoint is only for branches.
        if (branch.ParentChurchId is null)
            throw new InvalidOperationException(
                "This endpoint can only activate a branch.");

        // Confirm the parent headquarters is active.
        var parentChurch = await context.Churches
            .AsNoTracking()
            .SingleOrDefaultAsync(
                c => c.Id == branch.ParentChurchId,
                cancellationToken);

        if (parentChurch is null)
            throw new InvalidOperationException(
                "The parent headquarters was not found.");

        if (parentChurch.Status != ChurchStatus.Active)
            throw new InvalidOperationException(
                "The parent headquarters must be active before activating its branch.");

        // SuperAdmin or the parent headquarters' ChurchAdmin.
        var isSuperAdmin = await authorizationService.IsSuperAdminAsync(
            userId, cancellationToken);

        var isParentChurchAdmin = await authorizationService.HasChurchRoleAsync(
            userId,
            parentChurch.Id,
            RoleCodes.ChurchAdmin,
            cancellationToken);

        if (!isSuperAdmin && !isParentChurchAdmin)
            throw new UnauthorizedAccessException(
                "You are not authorized to activate this branch.");

        // Only Pending branches can be activated.
        if (branch.Status != ChurchStatus.Pending)
            throw new InvalidOperationException(
                $"Only Pending branches can be activated. Current status: {branch.Status}.");

        branch.Status = ChurchStatus.Active;
        branch.ActivatedAt = DateTimeOffset.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
    }
}
