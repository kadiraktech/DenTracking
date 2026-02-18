using System.ComponentModel.DataAnnotations;
using DenTracking.Business.DTOs;
using DenTracking.Domain.Entities;
using DenTracking.Domain.Enums;

namespace DenTracking.Web.ViewModels.Dental;

public class DentalHealthViewModel
{
    public string ActiveTab { get; set; } = "Durum";
    public IReadOnlyList<EntrySummaryDto> Last7DaysEntries { get; set; } = [];
    public IReadOnlyList<Goal> Goals { get; set; } = [];
    public IReadOnlyList<Note> Notes { get; set; } = [];
    public Recommendation? RandomRecommendation { get; set; }
    public int? ConfirmGoalId { get; set; }
}

public class AddGoalViewModel
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(100)]
    public string Period { get; set; } = string.Empty;

    [Required]
    public GoalImportance Importance { get; set; } = GoalImportance.Medium;
}

public class AddEntryViewModel
{
    [Required]
    public int GoalId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime EntryDate { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Time)]
    public TimeSpan EntryTime { get; set; } = DateTime.Now.TimeOfDay;

    [Range(1, 360)]
    public int DurationMinutes { get; set; } = 2;

    public bool Applied { get; set; }
}

public class AddNoteViewModel
{
    [Required]
    public string Text { get; set; } = string.Empty;

    public IFormFile? ImageFile { get; set; }
}

