using System.ComponentModel.DataAnnotations;

namespace frontend.src.Models.Requests;

public class RegisterHeadquartersRequest
{
    [Required]
    public string ChurchName { get; set; } = string.Empty;

    [Required]
    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    [EmailAddress]
    public string? ChurchEmail { get; set; }

    public string? ChurchPhoneNumber { get; set; }

    public string? Website { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? StateOrProvince { get; set; }

    public string? PostalCode { get; set; }

    public string CountryCode { get; set; } = "NG";

    public string TimeZone { get; set; } = "Africa/Lagos";

    public string CurrencyCode { get; set; } = "NGN";

    [Required]
    public string AdminFirstName { get; set; } = string.Empty;

    [Required]
    public string AdminLastName { get; set; } = string.Empty;

    public string? AdminMiddleName { get; set; }

    [Required]
    [EmailAddress]
    public string AdminEmail { get; set; } = string.Empty;

    public string? AdminPhoneNumber { get; set; }

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
