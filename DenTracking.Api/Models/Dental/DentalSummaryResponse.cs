namespace DenTracking.Api.Models.Dental;

public class DentalSummaryResponse
{
    public string? FullName { get; set; }
    public IReadOnlyList<object> Last7DaysEntries { get; set; } = [];
    public object? DailyRecommendation { get; set; }
}
