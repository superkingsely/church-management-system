
namespace api.src.Features.Users.GetUsers.DTOs;

public class GetUsersListResponse
{
    public int Count { get; set; }

    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalPages =>
        PageSize == 0
            ? 0
            : (int)Math.Ceiling((double)TotalCount / PageSize);

    public List<GetUserResponse> Items { get; set; } = [];
}

public class GetUserResponse
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public bool IsActive { get; set; }

    public bool IsEmailVerified { get; set; }

    public DateTimeOffset? EmailVerifiedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public UserMembershipListResponse Memberships { get; set; } = new();

    public UserRoleListResponse Roles { get; set; } = new();
}

public class UserMembershipListResponse
{
    public int Count { get; set; }

    public List<UserMembershipResponse> Items { get; set; } = [];
}

public class UserMembershipResponse
{
    public Guid MembershipId { get; set; }

    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public Guid? ParentChurchId { get; set; }

    public string? ParentChurchName { get; set; }

    public string MembershipStatus { get; set; } = string.Empty;

    public bool IsDefaultChurch { get; set; }

    public bool IsFoundingAdmin { get; set; }

    public DateTimeOffset? JoinedAt { get; set; }
}

public class UserRoleListResponse
{
    public int Count { get; set; }

    public List<UserRoleResponse> Items { get; set; } = [];
}

public class UserRoleResponse
{
    public Guid RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public string RoleCode { get; set; } = string.Empty;

    public Guid? ChurchId { get; set; }

    public string? ChurchName { get; set; }

    public bool IsPlatformRole => ChurchId is null;
}
