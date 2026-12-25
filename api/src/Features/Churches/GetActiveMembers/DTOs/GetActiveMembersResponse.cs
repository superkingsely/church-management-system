using domain.src.Enums;

namespace api.src.Features.Churches.GetActiveMembers.DTOs;

public class GetActiveMembersResponse
{
    public Guid MembershipId { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public MembershipStatus MembershipStatus { get; set; }

    public DateTimeOffset? JoinedAt { get; set; }
}