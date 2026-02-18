using DenTracking.Api.Common;
using DenTracking.Api.Models;
using DenTracking.Api.Models.Notes;
using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Api.Controllers;

[ApiController]
[Route("api/notes")]
[Authorize]
public class NotesController : ControllerBase
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private readonly INoteService _noteService;
    private readonly IWebHostEnvironment _environment;

    public NotesController(INoteService noteService, IWebHostEnvironment environment)
    {
        _noteService = noteService;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var notes = await _noteService.GetRecentNotesAsync(userId, cancellationToken);
        return Ok(notes);
    }

    [HttpPost]
    [RequestFormLimits(MultipartBodyLengthLimit = 10_000_000)]
    public async Task<ActionResult<ApiResult>> Create([FromForm] CreateNoteRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        string? imagePath = null;

        if (request.Image is not null && request.Image.Length > 0)
        {
            var extension = Path.GetExtension(request.Image.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest(ApiResult.Fail("Sadece jpeg/png dosyalari yuklenebilir."));
            }

            var webRootPath = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            }

            var uploadsPath = Path.Combine(webRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadsPath, fileName);

            await using var stream = System.IO.File.Create(fullPath);
            await request.Image.CopyToAsync(stream, cancellationToken);

            imagePath = $"/uploads/{fileName}";
        }

        var result = await _noteService.CreateNoteAsync(new NoteCreateDto
        {
            UserId = userId,
            Text = request.Text,
            ImagePath = imagePath
        }, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(ApiResult.Fail(result.Message));
        }

        return Ok(ApiResult.Ok(result.Message));
    }
}
