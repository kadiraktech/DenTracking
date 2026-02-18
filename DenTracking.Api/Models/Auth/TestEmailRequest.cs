using System.ComponentModel.DataAnnotations;

namespace DenTracking.Api.Models.Auth;

public class TestEmailRequest
{
    [Required, EmailAddress]
    public string ToEmail { get; set; } = string.Empty;
}
