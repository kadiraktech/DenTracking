using System.ComponentModel.DataAnnotations;

namespace DenTracking.Web.ViewModels.Profile;

public class ProfileViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }

    [DataType(DataType.Password)]
    [MinLength(8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).*$", ErrorMessage = "Sifre en az bir buyuk harf, bir kucuk harf ve bir rakam icermelidir.")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Sifreler eslesmiyor.")]
    public string? ConfirmPassword { get; set; }
}

