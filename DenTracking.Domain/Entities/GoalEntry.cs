using DenTracking.Domain.Common;

namespace DenTracking.Domain.Entities;

public class GoalEntry : BaseEntity
{
    public int GoalId { get; set; }
    public int UserId { get; set; }
    public DateOnly EntryDate { get; set; }
    public TimeOnly EntryTime { get; set; }
    public int DurationMinutes { get; set; }
    public bool Applied { get; set; }

    public Goal Goal { get; set; } = null!;
    public User User { get; set; } = null!;
}

