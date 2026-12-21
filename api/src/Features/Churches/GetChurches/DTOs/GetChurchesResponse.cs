using domain.src.Enums;

namespace api.src.Features.Churches.GetChurches.DTOs;

public class GetChurchesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public Guid? ParentChurchId { get; set; }
    public string? ParentChurchName { get; set; }
    public ChurchStatus Status { get; set; }
    public string? City { get; set; }
    public string? StateOrProvince { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}