using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using DenTracking.Business.Models;
using DenTracking.Data.Context;
using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DenTracking.Business.Services;

public class NoteService : INoteService
{
    private readonly DenTrackingDbContext _dbContext;

    public NoteService(DenTrackingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ServiceResult> CreateNoteAsync(NoteCreateDto dto, CancellationToken cancellationToken = default)
    {
        var note = new Note
        {
            UserId = dto.UserId,
            Text = dto.Text.Trim(),
            ImagePath = dto.ImagePath,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Notes.Add(note);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ServiceResult.Ok("Not eklendi.");
    }

    public async Task<IReadOnlyList<Note>> GetRecentNotesAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Notes
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(20)
            .ToListAsync(cancellationToken);
    }
}

