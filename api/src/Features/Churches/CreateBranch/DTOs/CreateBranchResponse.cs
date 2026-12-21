
using domain.src.Enums;

namespace api.src.Features.Churches.CreateBranch.DTOs;

public class CreateBranchResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public Guid ParentChurchId { get; set; }

    public string ParentChurchName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? AddressLine1 { get; set; }

    public string? City { get; set; }

    public string? StateOrProvince { get; set; }

    public string CountryCode { get; set; } = "NG";

    public string TimeZone { get; set; } = "Africa/Lagos";

    public string CurrencyCode { get; set; } = "NGN";

    public ChurchStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
