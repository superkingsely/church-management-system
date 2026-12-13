
using domain.src.Common;

namespace domain.src.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    // SHA-256 hash of the actual refresh token.
    public string TokenHash { get; set; } = string.Empty;

    // Identifies tokens belonging to the same rotation family.
    public Guid TokenFamilyId { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    // Hash of the replacement token, if rotated.
    public string? ReplacedByTokenHash { get; set; }

    public bool IsRevoked => RevokedAt.HasValue;

    public bool IsExpired => ExpiresAt <= DateTimeOffset.UtcNow;
}
