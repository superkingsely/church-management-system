
using domain.src.Common;
using domain.src.Enums;

namespace domain.src.Entities;

public class MembershipTransfer : BaseEntity
{
    // Member being transferred
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Original branch
    public Guid FromChurchId { get; set; }
    public Church FromChurch { get; set; } = null!;

    // Receiving branch
    public Guid ToChurchId { get; set; }
    public Church ToChurch { get; set; } = null!;

    // Transfer request and approval
    public Guid RequestedBy { get; set; }
    public Guid? ApprovedBy { get; set; }

    public DateTimeOffset RequestedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public DateTimeOffset? ApprovedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    // Transfer details
    public MembershipTransferStatus Status { get; set; }
        = MembershipTransferStatus.Pending;

    public string? Reason { get; set; }
    public string? Notes { get; set; }
}
