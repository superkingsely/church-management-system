
namespace api.src.Features.Churches.RegisterHeadquarters.DTOs;

public class RegisterHeadquartersRequest
{
    // Church information
    public string ChurchName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? ChurchEmail { get; set; }
    public string? ChurchPhoneNumber { get; set; }
    public string? Website { get; set; }

    // Church address
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? StateOrProvince { get; set; }
    public string? PostalCode { get; set; }

    public string CountryCode { get; set; } = "NG";
    public string TimeZone { get; set; } = "Africa/Lagos";
    public string CurrencyCode { get; set; } = "NGN";

    // First Church Administrator information
    public string AdminFirstName { get; set; } = string.Empty;
    public string AdminLastName { get; set; } = string.Empty;
    public string? AdminMiddleName { get; set; }

    public string AdminEmail { get; set; } = string.Empty;
    public string? AdminPhoneNumber { get; set; }

    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
