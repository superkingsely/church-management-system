using domain.src.Enums;

namespace api.src.Auth.Register.RegisterUser.DTOs;

public class RegisterUserResponse
{
    public Guid UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public MembershipStatus MembershipStatus { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public string Message { get; set; } = string.Empty;
}