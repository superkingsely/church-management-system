namespace frontend.src.Models.Auth.Responses;

public class CollectionResponse<T>
{
    public int Count { get; set; }

    public List<T> Items { get; set; } = new();
}

public class MeResponse
{
    public MeUserResponse User { get; set; } = new();

    public MeAuthorizationResponse Authorization { get; set; } = new();

    public DefaultChurchResponse? DefaultChurch { get; set; }

    public CollectionResponse<ChurchMembershipResponse>
        ChurchMemberships { get; set; } = new();
}

public class MeUserResponse
{
    public Guid UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string Email { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? ProfilePictureUrl { get; set; }
}

public class MeAuthorizationResponse
{
    public bool IsSuperAdmin { get; set; }

    public CollectionResponse<RoleResponse> PlatformRoles { get; set; } = new();
}

public class RoleResponse
{
    public Guid RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public string RoleCode { get; set; } = string.Empty;

    public string? Description { get; set; }
}

public class DefaultChurchResponse
{
    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;
}

public class ChurchMembershipResponse
{
    public Guid MembershipId { get; set; }

    public Guid ChurchId { get; set; }

    public string ChurchName { get; set; } = string.Empty;

    public string ChurchSlug { get; set; } = string.Empty;

    public Guid? ParentChurchId { get; set; }

    public string? ParentChurchName { get; set; }

    public string ChurchStatus { get; set; } = string.Empty;

    public string MembershipStatus { get; set; } = string.Empty;

    public bool IsDefaultChurch { get; set; }

    public bool IsFoundingAdmin { get; set; }

    public bool CanAccessChurch { get; set; }

    public CollectionResponse<RoleResponse> Roles { get; set; } = new();
}