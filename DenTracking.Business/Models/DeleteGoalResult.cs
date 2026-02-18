namespace DenTracking.Business.Models;

public class DeleteGoalResult
{
    public bool Success { get; set; }
    public bool RequiresConfirmation { get; set; }
    public string Message { get; set; } = string.Empty;
}

