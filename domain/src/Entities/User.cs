
using domain.src.Common;

namespace domain.src.Entities;

public class User : BaseEntity
{
    // Personal information
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string? ProfilePictureUrl { get; set; }

    // Account information
    public string Email { get; set; } = string.Empty;
    public string NormalizedEmail { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    // Authentication
    public string PasswordHash { get; set; } = string.Empty;
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString();

    // Verification
    public DateTimeOffset? EmailVerifiedAt { get; set; }
    public DateTimeOffset? PhoneVerifiedAt { get; set; }

    // Account security
    public bool IsActive { get; set; } = true;
    public int AccessFailedCount { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }

    // Relationships
    public ICollection<UserChurch> ChurchMemberships { get; set; }
        = new List<UserChurch>();

    public ICollection<UserRole> UserRoles { get; set; }
        = new List<UserRole>();
    
    public ICollection<RefreshToken> RefreshTokens { get; set; }
    = new List<RefreshToken>();
}
