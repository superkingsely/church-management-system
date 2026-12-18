
using domain.src.Common;
using domain.src.Enums;

namespace domain.src.Entities;

public class Church : BaseEntity
{
    // Church identity
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
    public string? Description { get; set; }

    // Contact information
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }

    // Address
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? StateOrProvince { get; set; }
    public string? PostalCode { get; set; }
    public string CountryCode { get; set; } = "NG";

    // Preferences
    public string TimeZone { get; set; } = "Africa/Lagos";
    public string CurrencyCode { get; set; } = "NGN";
    public string? LogoUrl { get; set; }

    // Status
    public ChurchStatus Status { get; set; } = ChurchStatus.Pending;
    public DateTimeOffset? ActivatedAt { get; set; }
    // Church hierarchy
    public Guid? ParentChurchId { get; set; }

    public Church? ParentChurch { get; set; }

    public ICollection<Church> Branches { get; set; }
        = new List<Church>();

    // Relationships
    public ICollection<UserChurch> Members { get; set; }
        = new List<UserChurch>();

    public ICollection<UserRole> UserRoles { get; set; }
        = new List<UserRole>();
}
