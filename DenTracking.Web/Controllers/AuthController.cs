using System.Security.Claims;
using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Web.ViewModels.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Web.Controllers;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel { BirthDate = DateTime.Today.AddYears(-18) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterAsync(new RegisterDto
        {
            Email = model.Email,
            Password = model.Password,
            FullName = model.FullName,
            BirthDate = DateOnly.FromDateTime(model.BirthDate)
        }, cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = "Kayit tamamlandi. Lutfen giris yapin.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(new LoginDto
        {
            Email = model.Email,
            Password = model.Password
        }, cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.UserId!.Value.ToString()),
            new(ClaimTypes.Email, result.Email!),
            new(ClaimTypes.Name, result.FullName ?? result.Email!)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyEmail(ForgotPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "E-posta zorunludur.");
            return View("ForgotPassword", model);
        }

        var verifyResult = await _authService.VerifyUserByEmailAsync(model.Email, cancellationToken);
        if (!verifyResult.Success || verifyResult.Data is null)
        {
            ModelState.AddModelError(string.Empty, "Kullanici bulunamadi.");
            return View("ForgotPassword", new ForgotPasswordViewModel { Email = model.Email });
        }

        return View("ForgotPassword", new ForgotPasswordViewModel
        {
            Email = model.Email,
            IsVerified = true,
            UserId = verifyResult.Data.Id
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ForgotPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!model.IsVerified)
        {
            ModelState.AddModelError(string.Empty, "Once e-posta dogrulamasi yapin.");
            return View("ForgotPassword", model);
        }

        if (string.IsNullOrWhiteSpace(model.NewPassword))
        {
            ModelState.AddModelError(nameof(model.NewPassword), "Yeni sifre zorunludur.");
            return View("ForgotPassword", model);
        }

        if (model.NewPassword != model.ConfirmPassword)
        {
            ModelState.AddModelError(nameof(model.ConfirmPassword), "Sifreler eslesmiyor.");
            return View("ForgotPassword", model);
        }

        var result = await _authService.ResetPasswordAsync(model.UserId, model.NewPassword, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View("ForgotPassword", model);
        }

        TempData["Success"] = "Sifreniz guncellendi.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}

