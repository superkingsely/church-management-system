using domain.src.Enums;

namespace api.src.Features.Churches.GetPendingMemberships.DTOs;

public class GetPendingMembershipsResponse
{
    public Guid MembershipId { get; set; }
    public Guid UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public Guid ChurchId { get; set; }
    public string ChurchName { get; set; } = string.Empty;

    public MembershipStatus MembershipStatus { get; set; }

    public DateTimeOffset RequestedAt { get; set; }
}