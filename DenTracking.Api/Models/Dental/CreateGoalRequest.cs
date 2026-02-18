using DenTracking.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DenTracking.Api.Models.Dental;

public class CreateGoalRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(600)]
    public string? Description { get; set; }

    [Required, MaxLength(50)]
    public string Period { get; set; } = string.Empty;

    [Required]
    public GoalImportance Importance { get; set; }
}
