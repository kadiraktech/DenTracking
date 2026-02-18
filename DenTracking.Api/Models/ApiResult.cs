namespace DenTracking.Api.Models;

public class ApiResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    public static ApiResult Ok(string message) => new() { Success = true, Message = message };
    public static ApiResult Fail(string message) => new() { Success = false, Message = message };
}
