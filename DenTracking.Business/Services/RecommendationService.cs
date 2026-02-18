using DenTracking.Business.Contracts;
using DenTracking.Data.Context;
using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DenTracking.Business.Services;

public class RecommendationService : IRecommendationService
{
    private readonly DenTrackingDbContext _dbContext;

    public RecommendationService(DenTrackingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Recommendation?> GetRandomActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Recommendations
            .Where(x => x.IsActive)
            .OrderBy(x => Guid.NewGuid())
            .FirstOrDefaultAsync(cancellationToken);
    }
}

