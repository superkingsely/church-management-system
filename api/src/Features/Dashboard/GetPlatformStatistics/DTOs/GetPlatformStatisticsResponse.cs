
namespace api.src.Features.Dashboard.GetPlatformStatistics.DTOs;

public class GetPlatformStatisticsResponse
{
    public int TotalChurches { get; set; }

    public int TotalHeadquarters { get; set; }

    public int TotalBranches { get; set; }

    public int ActiveChurches { get; set; }

    public int PendingChurches { get; set; }

    public int SuspendedChurches { get; set; }

    public int ArchivedChurches { get; set; }

    public int TotalUsers { get; set; }

    public int ActiveUsers { get; set; }

    public int InactiveUsers { get; set; }
}
