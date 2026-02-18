using DenTracking.Business.DTOs;
using DenTracking.Business.Models;
using DenTracking.Domain.Entities;

namespace DenTracking.Business.Contracts;

public interface ICryptoService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
    string Encrypt(string plaintext);
    string Decrypt(string encryptedValue);
}

public interface IEmailService
{
    Task SendHtmlEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
}

public interface IAuthService
{
    Task<ServiceResult> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
    Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult<User>> VerifyUserByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<ServiceResult> ResetPasswordAsync(int userId, string newPassword, CancellationToken cancellationToken = default);
}

public interface IUserService
{
    Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateProfileAsync(ProfileUpdateDto dto, CancellationToken cancellationToken = default);
    Task<string?> GetDecryptedPasswordAsync(int userId, CancellationToken cancellationToken = default);
}

public interface IGoalService
{
    Task<IReadOnlyList<Goal>> GetUserGoalsAsync(int userId, CancellationToken cancellationToken = default);
    Task<ServiceResult> CreateGoalAsync(GoalCreateDto dto, CancellationToken cancellationToken = default);
    Task<DeleteGoalResult> DeleteGoalAsync(int userId, int goalId, bool confirmed, CancellationToken cancellationToken = default);
}

public interface IEntryService
{
    Task<ServiceResult> CreateEntryAsync(GoalEntryCreateDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EntrySummaryDto>> GetLast7DaysSummaryAsync(int userId, CancellationToken cancellationToken = default);
}

public interface INoteService
{
    Task<ServiceResult> CreateNoteAsync(NoteCreateDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Note>> GetRecentNotesAsync(int userId, CancellationToken cancellationToken = default);
}

public interface IRecommendationService
{
    Task<Recommendation?> GetRandomActiveAsync(CancellationToken cancellationToken = default);
}

