using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Web.Extensions;
using DenTracking.Web.ViewModels.Dental;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Web.Controllers;

[Authorize]
public class DentalHealthController : Controller
{
    private readonly IGoalService _goalService;
    private readonly IEntryService _entryService;
    private readonly INoteService _noteService;
    private readonly IRecommendationService _recommendationService;
    private readonly IWebHostEnvironment _environment;

    public DentalHealthController(
        IGoalService goalService,
        IEntryService entryService,
        INoteService noteService,
        IRecommendationService recommendationService,
        IWebHostEnvironment environment)
    {
        _goalService = goalService;
        _entryService = entryService;
        _noteService = noteService;
        _recommendationService = recommendationService;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string tab = "Durum", CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var model = await BuildModel(userId, tab, cancellationToken);

        if (TempData["ConfirmGoalId"] is int confirmGoalId)
        {
            model.ConfirmGoalId = confirmGoalId;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGoal(AddGoalViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Hedef alanlarini kontrol edin.";
            return RedirectToAction(nameof(Index), new { tab = "Hedef" });
        }

        var result = await _goalService.CreateGoalAsync(new GoalCreateDto
        {
            UserId = User.GetUserId(),
            Title = model.Title,
            Description = model.Description,
            Period = model.Period,
            Importance = model.Importance
        }, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index), new { tab = "Hedef" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGoal(int goalId, bool confirmed, CancellationToken cancellationToken)
    {
        var result = await _goalService.DeleteGoalAsync(User.GetUserId(), goalId, confirmed, cancellationToken);

        if (result.RequiresConfirmation)
        {
            TempData["ConfirmGoalId"] = goalId;
            TempData["Error"] = result.Message;
        }
        else
        {
            TempData[result.Success ? "Success" : "Error"] = result.Message;
        }

        return RedirectToAction(nameof(Index), new { tab = "Hedef" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEntry(AddEntryViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Durum kaydi icin tum alanlari kontrol edin.";
            return RedirectToAction(nameof(Index), new { tab = "Durum" });
        }

        var result = await _entryService.CreateEntryAsync(new GoalEntryCreateDto
        {
            UserId = User.GetUserId(),
            GoalId = model.GoalId,
            EntryDate = DateOnly.FromDateTime(model.EntryDate),
            EntryTime = TimeOnly.FromTimeSpan(model.EntryTime),
            DurationMinutes = model.DurationMinutes,
            Applied = model.Applied
        }, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index), new { tab = "Durum" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(AddNoteViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Not metni zorunludur.";
            return RedirectToAction(nameof(Index), new { tab = "Durum" });
        }

        string? imagePath = null;

        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            var extension = Path.GetExtension(model.ImageFile.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png" };

            if (!allowed.Contains(extension))
            {
                TempData["Error"] = "Sadece jpeg/png yuklenebilir.";
                return RedirectToAction(nameof(Index), new { tab = "Durum" });
            }

            var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsRoot);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadsRoot, fileName);

            await using var stream = System.IO.File.Create(fullPath);
            await model.ImageFile.CopyToAsync(stream, cancellationToken);

            imagePath = $"/uploads/{fileName}";
        }

        var result = await _noteService.CreateNoteAsync(new NoteCreateDto
        {
            UserId = User.GetUserId(),
            Text = model.Text,
            ImagePath = imagePath
        }, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index), new { tab = "Durum" });
    }

    private async Task<DentalHealthViewModel> BuildModel(int userId, string tab, CancellationToken cancellationToken)
    {
        return new DentalHealthViewModel
        {
            ActiveTab = tab,
            Last7DaysEntries = await _entryService.GetLast7DaysSummaryAsync(userId, cancellationToken),
            Goals = await _goalService.GetUserGoalsAsync(userId, cancellationToken),
            Notes = await _noteService.GetRecentNotesAsync(userId, cancellationToken),
            RandomRecommendation = await _recommendationService.GetRandomActiveAsync(cancellationToken)
        };
    }
}

