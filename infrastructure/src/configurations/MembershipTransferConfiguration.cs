using domain.src.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace infrastructure.src.configurations;

public class MembershipTransferConfiguration
    : IEntityTypeConfiguration<MembershipTransfer>
{
    public void Configure(EntityTypeBuilder<MembershipTransfer> builder)
    {
        builder.ToTable("MembershipTransfers", table =>
        {
            // Prevent transferring a member to the same branch.
            table.HasCheckConstraint(
                "CK_MembershipTransfers_DifferentBranches",
                "\"FromChurchId\" <> \"ToChurchId\"");
        });

        builder.HasKey(mt => mt.Id);

        // Member being transferred.
        builder.HasOne(mt => mt.User)
            .WithMany()
            .HasForeignKey(mt => mt.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Original branch.
        builder.HasOne(mt => mt.FromChurch)
            .WithMany()
            .HasForeignKey(mt => mt.FromChurchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Receiving branch.
        builder.HasOne(mt => mt.ToChurch)
            .WithMany()
            .HasForeignKey(mt => mt.ToChurchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Administrator who requested the transfer.
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(mt => mt.RequestedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Administrator who approved the transfer.
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(mt => mt.ApprovedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Store transfer status as text.
        builder.Property(mt => mt.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(mt => mt.Reason)
            .HasMaxLength(500);

        builder.Property(mt => mt.Notes)
            .HasMaxLength(2000);

        // Only one pending transfer request per member.
        builder.HasIndex(mt => mt.UserId)
            .IsUnique()
            .HasFilter("\"Status\" = 'Pending'");

        // Useful indexes for transfer history and branch lookups.
        builder.HasIndex(mt => mt.FromChurchId);

        builder.HasIndex(mt => mt.ToChurchId);

        builder.HasIndex(mt => mt.Status);

        builder.HasIndex(mt => mt.RequestedAt);
    }
}