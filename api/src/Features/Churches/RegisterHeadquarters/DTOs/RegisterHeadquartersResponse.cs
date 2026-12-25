
using domain.src.Enums;

namespace api.src.Features.Churches.RegisterHeadquarters.DTOs;

public class RegisterHeadquartersResponse
{
    // Church information
    public Guid ChurchId { get; set; }
    public string ChurchName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public ChurchStatus ChurchStatus { get; set; }

    // First administrator account
    public Guid AdminUserId { get; set; }
    public string AdminFullName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;

    // Church membership
    public Guid MembershipId { get; set; }
    public MembershipStatus MembershipStatus { get; set; }

    public string Message { get; set; } = string.Empty;
}
