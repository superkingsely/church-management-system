
namespace frontend.src.Models.Churches;

public class ChurchesResponse
{
    public int Count { get; set; }

    public List<ChurchResponse> Items { get; set; } = [];
}

public class ChurchResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public Guid? ParentChurchId { get; set; }

    public string? ParentChurchName { get; set; }

    public bool IsHeadquarters { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? StateOrProvince { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public List<ChurchResponse> Branches { get; set; } = [];
}
