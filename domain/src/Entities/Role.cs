
using domain.src.Common;

namespace domain.src.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; } = true;

    // Relationships
    public ICollection<UserRole> UserRoles { get; set; }
        = new List<UserRole>();
}
