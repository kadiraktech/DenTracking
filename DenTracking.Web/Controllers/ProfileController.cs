using System.Security.Claims;
using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Web.Extensions;
using DenTracking.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(User.GetUserId(), cancellationToken);
        if (user is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(new ProfileViewModel
        {
            Email = user.Email,
            FullName = user.FullName,
            BirthDate = user.BirthDate.ToDateTime(TimeOnly.MinValue)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.GetUserId();
        var result = await _userService.UpdateProfileAsync(new ProfileUpdateDto
        {
            UserId = userId,
            Email = model.Email,
            FullName = model.FullName,
            BirthDate = DateOnly.FromDateTime(model.BirthDate),
            NewPassword = model.NewPassword
        }, cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, model.Email),
            new(ClaimTypes.Name, model.FullName)
        };

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        TempData["Success"] = "Profil guncellendi.";
        return RedirectToAction(nameof(Index));
    }
}

