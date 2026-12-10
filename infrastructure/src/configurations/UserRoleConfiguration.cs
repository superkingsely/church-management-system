
using domain.src.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.src.configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");

        builder.HasKey(ur => ur.Id);

        // Prevent duplicate platform-level role assignments.
        builder.HasIndex(ur => new { ur.UserId, ur.RoleId })
            .IsUnique()
            .HasFilter("\"ChurchId\" IS NULL");

        // Prevent duplicate church-specific role assignments.
        builder.HasIndex(ur => new
        {
            ur.UserId,
            ur.RoleId,
            ur.ChurchId
        })
        .IsUnique()
        .HasFilter("\"ChurchId\" IS NOT NULL");

        // User relationship
        builder.HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Role relationship
        builder.HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Church relationship (optional)
        builder.HasOne(ur => ur.Church)
            .WithMany(c => c.UserRoles)
            .HasForeignKey(ur => ur.ChurchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
