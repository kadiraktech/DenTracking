using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Business.Models;
using DenTracking.Business.Validators;
using DenTracking.Data.Context;
using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DenTracking.Business.Services;

public class AuthService : IAuthService
{
    private readonly DenTrackingDbContext _dbContext;
    private readonly ICryptoService _cryptoService;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        DenTrackingDbContext dbContext,
        ICryptoService cryptoService,
        IEmailService emailService,
        ILogger<AuthService> logger)
    {
        _dbContext = dbContext;
        _cryptoService = cryptoService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ServiceResult> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var exists = await _dbContext.Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (exists)
        {
            return ServiceResult.Fail("Bu e-posta zaten kayitli.");
        }

        if (!PasswordPolicyValidator.IsValid(dto.Password))
        {
            return ServiceResult.Fail(PasswordPolicyValidator.RequirementMessage);
        }

        var user = new User
        {
            Email = normalizedEmail,
            FullName = dto.FullName.Trim(),
            BirthDate = dto.BirthDate,
            PasswordHash = _cryptoService.HashPassword(dto.Password),
            PasswordEncrypted = _cryptoService.Encrypt(dto.Password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        try
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Registration DB failure for {Email}. Message:{ErrorMessage} Inner:{InnerMessage} Details:{ErrorDetails}",
                MaskEmail(normalizedEmail),
                ex.Message,
                ex.InnerException?.Message,
                ex.ToString());
            return ServiceResult.Fail("Kayit tamamlanamadi. Veritabani kayit hatasi olustu.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Registration unexpected DB failure for {Email}. Message:{ErrorMessage} Inner:{InnerMessage} Details:{ErrorDetails}",
                MaskEmail(normalizedEmail),
                ex.Message,
                ex.InnerException?.Message,
                ex.ToString());
            return ServiceResult.Fail("Kayit tamamlanamadi. Beklenmeyen veritabani hatasi olustu.");
        }

        try
        {
            var html = $"<h2>Kayit Basarili</h2><p>Merhaba {user.FullName},</p><p>Agiz ve Dis Sagligi Takip uygulamasina kaydiniz basariyla tamamlandi.</p>";
            await _emailService.SendHtmlEmailAsync(user.Email, "DenTracking Kayit Basarili", html, cancellationToken);
            return ServiceResult.Ok("Kayit basarili.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Registration SMTP failure for {Email}. Message:{ErrorMessage} Inner:{InnerMessage} Details:{ErrorDetails}",
                MaskEmail(normalizedEmail),
                ex.Message,
                ex.InnerException?.Message,
                ex.ToString());
            return ServiceResult.Ok("Kayıt oluşturuldu ancak doğrulama e-postası gönderilemedi. SMTP ayarlarını kontrol edin.");
        }
    }

    public async Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return new LoginResultDto { Success = false, Message = "Kullanici bulunamadi." };
        }

        var passwordCorrect = _cryptoService.VerifyPassword(dto.Password, user.PasswordHash);
        if (!passwordCorrect)
        {
            return new LoginResultDto { Success = false, Message = "Sifre yanlis." };
        }

        return new LoginResultDto
        {
            Success = true,
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Message = "Giris basarili."
        };
    }

    public async Task<ServiceResult<User>> VerifyUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return ServiceResult<User>.Fail("Kullanici bulunamadi.");
        }

        return ServiceResult<User>.Ok(user);
    }

    public async Task<ServiceResult> ResetPasswordAsync(int userId, string newPassword, CancellationToken cancellationToken = default)
    {
        if (!PasswordPolicyValidator.IsValid(newPassword))
        {
            return ServiceResult.Fail(PasswordPolicyValidator.RequirementMessage);
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
        {
            return ServiceResult.Fail("Kullanici bulunamadi.");
        }

        user.PasswordHash = _cryptoService.HashPassword(newPassword);
        user.PasswordEncrypted = _cryptoService.Encrypt(newPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok("Sifre guncellendi.");
    }

    private static string MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return "***";
        }

        var parts = email.Split('@', 2);
        if (parts[0].Length <= 2)
        {
            return $"**@{parts[1]}";
        }

        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }
}
