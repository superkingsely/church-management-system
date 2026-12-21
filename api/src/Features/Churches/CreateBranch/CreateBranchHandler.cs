
using api.src.Features.Churches.CreateBranch.DTOs;
using api.src.Features.Users.Services;
using domain.src.Entities;
using infrastructure.src.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api.src.Features.Churches.CreateBranch;

public class CreateBranchHandler(
    ApplicationDbContext context,
    IUserAuthorizationService authorizationService)
{
    public async Task<CreateBranchResponse> HandleAsync(
        Guid userId,
        Guid parentChurchId,
        CreateBranchRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Find the parent church.
        var parentChurch = await context.Churches
            .AsNoTracking()
            .SingleOrDefaultAsync(
                c => c.Id == parentChurchId,
                cancellationToken);

        if (parentChurch is null)
            throw new KeyNotFoundException(
                "The parent church was not found.");

        // 2. Check whether the user can create branches
        // under this particular headquarters.
        var canCreateBranch =
            await authorizationService.CanCreateBranchAsync(
                userId,
                parentChurchId,
                cancellationToken);

        if (!canCreateBranch)
            throw new UnauthorizedAccessException(
                "You are not authorized to create a branch under this church.");

        // 3. Normalize and validate the input.
        var branchName = request.Name.Trim();
        var branchSlug = request.Slug.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(branchName))
            throw new ArgumentException(
                "Branch name is required.");

        if (string.IsNullOrWhiteSpace(branchSlug))
            throw new ArgumentException(
                "Branch slug is required.");

        // 4. Check whether the slug is already being used.
        // Slugs are globally unique in the Churches table.
        var slugExists = await context.Churches
            .AsNoTracking()
            .AnyAsync(
                c => c.Slug == branchSlug,
                cancellationToken);

        if (slugExists)
            throw new InvalidOperationException(
                "A church or branch with this slug already exists.");

        // 5. Create the branch.
        var branch = new Church
        {
            Name = branchName,
            Slug = branchSlug,

            // Always use the verified parent church ID.
            ParentChurchId = parentChurch.Id,

            Description = request.Description?.Trim(),
            Email = request.Email?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            Website = request.Website?.Trim(),

            AddressLine1 = request.AddressLine1?.Trim(),
            AddressLine2 = request.AddressLine2?.Trim(),
            City = request.City?.Trim(),
            StateOrProvince = request.StateOrProvince?.Trim(),
            PostalCode = request.PostalCode?.Trim(),

            // Inherit headquarters settings when omitted.
            CountryCode = string.IsNullOrWhiteSpace(request.CountryCode)
                ? parentChurch.CountryCode
                : request.CountryCode.Trim().ToUpperInvariant(),

            TimeZone = string.IsNullOrWhiteSpace(request.TimeZone)
                ? parentChurch.TimeZone
                : request.TimeZone.Trim(),

            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode)
                ? parentChurch.CurrencyCode
                : request.CurrencyCode.Trim().ToUpperInvariant()

            // Status defaults to Pending from the Church entity.
        };

        // 6. Add and save the branch.
        context.Churches.Add(branch);

        await context.SaveChangesAsync(cancellationToken);

        // 7. Return the created branch.
        return new CreateBranchResponse
        {
            Id = branch.Id,
            Name = branch.Name,
            Slug = branch.Slug,

            ParentChurchId = parentChurch.Id,
            ParentChurchName = parentChurch.Name,

            Description = branch.Description,
            Email = branch.Email,
            PhoneNumber = branch.PhoneNumber,

            AddressLine1 = branch.AddressLine1,
            City = branch.City,
            StateOrProvince = branch.StateOrProvince,

            CountryCode = branch.CountryCode,
            TimeZone = branch.TimeZone,
            CurrencyCode = branch.CurrencyCode,

            Status = branch.Status,
            CreatedAt = branch.CreatedAt
        };
    }
}
