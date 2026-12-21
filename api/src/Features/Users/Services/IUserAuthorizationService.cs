namespace api.src.Features.Users.Services;

public interface IUserAuthorizationService
{
    Task<bool> IsSuperAdminAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsActiveChurchMemberAsync(
        Guid userId,
        Guid churchId,
        CancellationToken cancellationToken = default);

    Task<bool> HasChurchRoleAsync(
        Guid userId,
        Guid churchId,
        string roleCode,
        CancellationToken cancellationToken = default);

    Task<bool> CanAccessChurchAsync(
        Guid userId,
        Guid churchId,
        CancellationToken cancellationToken = default);

    // Checks whether a user can create branches
    // under a particular headquarters.
    Task<bool> CanCreateBranchAsync(
        Guid userId,
        Guid parentChurchId,
        CancellationToken cancellationToken = default);
}