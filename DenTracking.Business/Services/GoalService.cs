using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Business.Models;
using DenTracking.Data.Context;
using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DenTracking.Business.Services;

public class GoalService : IGoalService
{
    private readonly DenTrackingDbContext _dbContext;

    public GoalService(DenTrackingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Goal>> GetUserGoalsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Goals
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult> CreateGoalAsync(GoalCreateDto dto, CancellationToken cancellationToken = default)
    {
        var goal = new Goal
        {
            UserId = dto.UserId,
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Period = dto.Period.Trim(),
            Importance = dto.Importance,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Goals.Add(goal);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok("Hedef eklendi.");
    }

    public async Task<DeleteGoalResult> DeleteGoalAsync(int userId, int goalId, bool confirmed, CancellationToken cancellationToken = default)
    {
        var goal = await _dbContext.Goals
            .Include(x => x.GoalEntries)
            .FirstOrDefaultAsync(x => x.Id == goalId && x.UserId == userId && !x.IsDeleted, cancellationToken);

        if (goal is null)
        {
            return new DeleteGoalResult { Success = false, Message = "Hedef bulunamadi." };
        }

        var hasEntries = goal.GoalEntries.Any();
        if (hasEntries && !confirmed)
        {
            return new DeleteGoalResult
            {
                Success = false,
                RequiresConfirmation = true,
                Message = "Bu hedefe ait kayitlar var. Silmek istediginize emin misiniz?"
            };
        }

        goal.IsDeleted = true;
        goal.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteGoalResult { Success = true, Message = "Hedef silindi." };
    }
}

