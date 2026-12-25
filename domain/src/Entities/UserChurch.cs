
using domain.src.Common;
using domain.src.Enums;

namespace domain.src.Entities;

public class UserChurch : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid ChurchId { get; set; }
    public Church Church { get; set; } = null!;

    public MembershipStatus Status { get; set; }
        = MembershipStatus.Pending;

    public DateTimeOffset? JoinedAt { get; set; }
    public DateTimeOffset? LeftAt { get; set; }

    public bool IsDefaultChurch { get; set; }
     // Identifies the person who registered the headquarters.
    public bool IsFoundingAdmin { get; set; }
}
