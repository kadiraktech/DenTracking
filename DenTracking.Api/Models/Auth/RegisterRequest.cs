using System.ComponentModel.DataAnnotations;

namespace DenTracking.Api.Models.Auth;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateOnly BirthDate { get; set; }
}
