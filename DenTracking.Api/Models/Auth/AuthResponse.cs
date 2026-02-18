namespace DenTracking.Api.Models.Auth;

public class AuthResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? AccessToken { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
}
