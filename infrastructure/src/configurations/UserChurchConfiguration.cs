
using domain.src.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.src.configurations;

public class UserChurchConfiguration : IEntityTypeConfiguration<UserChurch>
{
    public void Configure(EntityTypeBuilder<UserChurch> builder)
    {
        builder.ToTable("UserChurches");

        builder.HasKey(uc => uc.Id);

        builder.HasIndex(uc => new { uc.UserId, uc.ChurchId })
            .IsUnique();

        builder.Property(uc => uc.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(uc => uc.IsDefaultChurch)
            .HasDefaultValue(false);

        builder.Property(uc => uc.IsFoundingAdmin)
            .HasDefaultValue(false);

        // User relationship
        builder.HasOne(uc => uc.User)
            .WithMany(u => u.ChurchMemberships)
            .HasForeignKey(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Church relationship
        builder.HasOne(uc => uc.Church)
            .WithMany(c => c.Members)
            .HasForeignKey(uc => uc.ChurchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
