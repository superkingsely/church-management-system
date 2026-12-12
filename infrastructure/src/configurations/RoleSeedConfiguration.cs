using domain.src.Constants;
using domain.src.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.src.configurations;

public class RoleSeedConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasData(
            new Role
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                Name = "Super Admin",
                Code = RoleCodes.SuperAdmin,
                Description = "Platform-wide administrator.",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00+00:00")
            },
            new Role
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                Name = "Church Admin",
                Code = RoleCodes.ChurchAdmin,
                Description = "Primary administrator of a church.",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00+00:00")
            },
            new Role
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                Name = "Sub Admin",
                Code = RoleCodes.SubAdmin,
                Description = "Additional administrator of a church.",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00+00:00")
            },
            new Role
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                Name = "Church Member",
                Code = RoleCodes.ChurchMember,
                Description = "Regular member of a church.",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00+00:00")
            }
        );
    }
}