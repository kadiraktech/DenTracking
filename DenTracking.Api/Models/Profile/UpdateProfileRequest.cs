using System.ComponentModel.DataAnnotations;

namespace DenTracking.Api.Models.Profile;

public class UpdateProfileRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateOnly BirthDate { get; set; }

    public string? NewPassword { get; set; }
}
