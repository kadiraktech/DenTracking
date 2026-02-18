using DenTracking.Domain.Common;

namespace DenTracking.Domain.Entities;

public class Recommendation : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

