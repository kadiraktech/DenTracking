using DenTracking.Business.Contracts;
using DenTracking.Web.Extensions;
using DenTracking.Web.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IUserService _userService;
    private readonly IEntryService _entryService;
    private readonly IRecommendationService _recommendationService;

    public HomeController(IUserService userService, IEntryService entryService, IRecommendationService recommendationService)
    {
        _userService = userService;
        _entryService = entryService;
        _recommendationService = recommendationService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return RedirectToAction("Login", "Auth");
        }

        var user = await _userService.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var model = new HomeDashboardViewModel
        {
            FullName = user.FullName,
            Last7DaysEntries = await _entryService.GetLast7DaysSummaryAsync(userId, cancellationToken),
            RandomRecommendation = await _recommendationService.GetRandomActiveAsync(cancellationToken)
        };

        return View(model);
    }
}

