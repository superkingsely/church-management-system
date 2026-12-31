
namespace frontend.src.Models.Churches;

public class PendingChurchesResponse
{
    public int Count { get; set; }

    public List<PendingChurchResponse> Items { get; set; } = [];
}

public class PendingChurchResponse
{
    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? RegistrationNumber { get; set; }

    public string? Description { get; set; }

    public string? ChurchEmail { get; set; }

    public string? ChurchPhoneNumber { get; set; }

    public string? Website { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? StateOrProvince { get; set; }

    public string? PostalCode { get; set; }

    public string CountryCode { get; set; } = string.Empty;

    public string TimeZone { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    public string ChurchStatus { get; set; } = string.Empty;

    public DateTimeOffset RegisteredAt { get; set; }

    public FoundingAdministratorResponse FoundingAdministrator { get; set; }
        = new();
}

public class FoundingAdministratorResponse
{
    public Guid UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string MembershipStatus { get; set; } = string.Empty;
}
