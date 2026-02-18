using DenTracking.Business.DTOs;
using DenTracking.Domain.Entities;

namespace DenTracking.Web.ViewModels.Home;

public class HomeDashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public IReadOnlyList<EntrySummaryDto> Last7DaysEntries { get; set; } = [];
    public Recommendation? RandomRecommendation { get; set; }
}

