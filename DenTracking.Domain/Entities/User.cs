using DenTracking.Domain.Common;

namespace DenTracking.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordEncrypted { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }

    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    public ICollection<GoalEntry> GoalEntries { get; set; } = new List<GoalEntry>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}

