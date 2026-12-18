
using domain.src.Entities;
using domain.src.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.src.configurations;

public class MembershipTransferConfiguration
    : IEntityTypeConfiguration<MembershipTransfer>
{
    public void Configure(EntityTypeBuilder<MembershipTransfer> builder)
    {
        builder.ToTable("MembershipTransfers");

        builder.HasKey(mt => mt.Id);

        // Member being transferred
        builder.HasOne(mt => mt.User)
            .WithMany()
            .HasForeignKey(mt => mt.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Original branch
        builder.HasOne(mt => mt.FromChurch)
            .WithMany()
            .HasForeignKey(mt => mt.FromChurchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Receiving branch
        builder.HasOne(mt => mt.ToChurch)
            .WithMany()
            .HasForeignKey(mt => mt.ToChurchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Administrator who requested the transfer
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(mt => mt.RequestedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Administrator who approved the transfer
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(mt => mt.ApprovedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Transfer status stored as text
        builder.Property(mt => mt.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(mt => mt.Reason)
            .HasMaxLength(500);

        builder.Property(mt => mt.Notes)
            .HasMaxLength(2000);

        // Useful indexes for member transfer history
        builder.HasIndex(mt => mt.UserId);

        builder.HasIndex(mt => mt.FromChurchId);

        builder.HasIndex(mt => mt.ToChurchId);

        builder.HasIndex(mt => mt.Status);

        builder.HasIndex(mt => mt.RequestedAt);
    }
}
