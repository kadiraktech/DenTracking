using DenTracking.Domain.Enums;

namespace DenTracking.Business.DTOs;

public class RegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class ProfileUpdateDto
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? NewPassword { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
}

public class GoalCreateDto
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Period { get; set; } = string.Empty;
    public GoalImportance Importance { get; set; }
}

public class GoalEntryCreateDto
{
    public int UserId { get; set; }
    public int GoalId { get; set; }
    public DateOnly EntryDate { get; set; }
    public TimeOnly EntryTime { get; set; }
    public int DurationMinutes { get; set; }
    public bool Applied { get; set; }
}

public class NoteCreateDto
{
    public int UserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
}

