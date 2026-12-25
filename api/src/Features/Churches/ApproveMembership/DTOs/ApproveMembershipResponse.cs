
using domain.src.Enums;

namespace api.src.Features.Churches.ApproveMembership.DTOs;

public class ApproveMembershipResponse
{
    public Guid MembershipId { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public MembershipStatus MembershipStatus { get; set; }

    public DateTimeOffset? JoinedAt { get; set; }

    public string AssignedRole { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
