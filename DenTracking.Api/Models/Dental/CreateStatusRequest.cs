using System.ComponentModel.DataAnnotations;

namespace DenTracking.Api.Models.Dental;

public class CreateStatusRequest
{
    [Required]
    public int GoalId { get; set; }

    [Required]
    public DateOnly EntryDate { get; set; }

    [Required]
    public TimeOnly EntryTime { get; set; }

    [Range(1, 240)]
    public int DurationMinutes { get; set; }

    public bool Applied { get; set; }
}
