namespace frontend.src.Models.Responses;

public class RegisterHeadquartersResponse
{
    public Guid ChurchId { get; set; }
    public string ChurchName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ChurchStatus { get; set; } = string.Empty;

    public Guid AdminUserId { get; set; }
    public string AdminFullName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;

    public Guid MembershipId { get; set; }
    public string MembershipStatus { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
