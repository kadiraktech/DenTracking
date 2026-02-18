using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Business.Models;
using DenTracking.Data.Context;
using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DenTracking.Business.Services;

public class EntryService : IEntryService
{
    private readonly DenTrackingDbContext _dbContext;

    public EntryService(DenTrackingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ServiceResult> CreateEntryAsync(GoalEntryCreateDto dto, CancellationToken cancellationToken = default)
    {
        var goal = await _dbContext.Goals.FirstOrDefaultAsync(x => x.Id == dto.GoalId && x.UserId == dto.UserId && !x.IsDeleted, cancellationToken);
        if (goal is null)
        {
            return ServiceResult.Fail("Hedef bulunamadi.");
        }

        var entry = new GoalEntry
        {
            GoalId = dto.GoalId,
            UserId = dto.UserId,
            EntryDate = dto.EntryDate,
            EntryTime = dto.EntryTime,
            DurationMinutes = dto.DurationMinutes,
            Applied = dto.Applied,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.GoalEntries.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok("Durum kaydi eklendi.");
    }

    public async Task<IReadOnlyList<EntrySummaryDto>> GetLast7DaysSummaryAsync(int userId, CancellationToken cancellationToken = default)
    {
        var threshold = DateOnly.FromDateTime(DateTime.Today.AddDays(-6));

        return await _dbContext.GoalEntries
            .Where(x => x.UserId == userId && x.EntryDate >= threshold)
            .OrderByDescending(x => x.EntryDate)
            .ThenByDescending(x => x.EntryTime)
            .Select(x => new EntrySummaryDto
            {
                GoalId = x.GoalId,
                GoalTitle = x.Goal.Title,
                EntryDate = x.EntryDate,
                EntryTime = x.EntryTime,
                DurationMinutes = x.DurationMinutes,
                Applied = x.Applied
            })
            .ToListAsync(cancellationToken);
    }
}

