using DenTracking.Domain.Common;
using DenTracking.Domain.Enums;

namespace DenTracking.Domain.Entities;

public class Goal : BaseEntity
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Period { get; set; } = string.Empty;
    public GoalImportance Importance { get; set; }
    public bool IsDeleted { get; set; }

    public User User { get; set; } = null!;
    public ICollection<GoalEntry> GoalEntries { get; set; } = new List<GoalEntry>();
}

