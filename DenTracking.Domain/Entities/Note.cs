using DenTracking.Domain.Common;

namespace DenTracking.Domain.Entities;

public class Note : BaseEntity
{
    public int UserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? ImagePath { get; set; }

    public User User { get; set; } = null!;
}

