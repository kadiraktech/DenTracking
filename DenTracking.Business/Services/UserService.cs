using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Business.Models;
using DenTracking.Business.Validators;
using DenTracking.Data.Context;
using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DenTracking.Business.Services;

public class UserService : IUserService
{
    private readonly DenTrackingDbContext _dbContext;
    private readonly ICryptoService _cryptoService;

    public UserService(DenTrackingDbContext dbContext, ICryptoService cryptoService)
    {
        _dbContext = dbContext;
        _cryptoService = cryptoService;
    }

    public Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
    }

    public async Task<ServiceResult> UpdateProfileAsync(ProfileUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == dto.UserId, cancellationToken);
        if (user is null)
        {
            return ServiceResult.Fail("Kullanici bulunamadi.");
        }

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var emailInUse = await _dbContext.Users.AnyAsync(x => x.Email == normalizedEmail && x.Id != dto.UserId, cancellationToken);
        if (emailInUse)
        {
            return ServiceResult.Fail("Bu e-posta zaten kullanimda.");
        }

        user.Email = normalizedEmail;
        user.FullName = dto.FullName.Trim();
        user.BirthDate = dto.BirthDate;

        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            if (!PasswordPolicyValidator.IsValid(dto.NewPassword))
            {
                return ServiceResult.Fail(PasswordPolicyValidator.RequirementMessage);
            }

            user.PasswordHash = _cryptoService.HashPassword(dto.NewPassword);
            user.PasswordEncrypted = _cryptoService.Encrypt(dto.NewPassword);
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok("Profil guncellendi.");
    }

    public async Task<string?> GetDecryptedPasswordAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        return _cryptoService.Decrypt(user.PasswordEncrypted);
    }
}

