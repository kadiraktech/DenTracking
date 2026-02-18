namespace DenTracking.Business.DTOs;

public class LoginResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
}

public class EntrySummaryDto
{
    public int GoalId { get; set; }
    public string GoalTitle { get; set; } = string.Empty;
    public DateOnly EntryDate { get; set; }
    public TimeOnly EntryTime { get; set; }
    public int DurationMinutes { get; set; }
    public bool Applied { get; set; }
}

