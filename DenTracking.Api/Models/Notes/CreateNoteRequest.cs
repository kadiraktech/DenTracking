using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DenTracking.Api.Models.Notes;

public class CreateNoteRequest
{
    [Required, MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    public IFormFile? Image { get; set; }
}
