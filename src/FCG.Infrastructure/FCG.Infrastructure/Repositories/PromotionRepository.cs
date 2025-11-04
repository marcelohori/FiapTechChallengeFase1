using FCG.Domain.Entities;
using FCG.Domain.Repositories;
using FCG.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Repositories;

public class PromotionRepository : Repository<Promotion>, IPromotionRepository
{
    public PromotionRepository(FcgDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Promotion>> GetActivePromotionsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Include(p => p.Game)
            .Where(p => p.Period.StartDate <= now && p.Period.EndDate >= now)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Promotion>> GetPromotionsByGameAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.GameId == gameId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Promotion?> GetActivePromotionForGameAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(p => p.GameId == gameId &&
                       p.Period.StartDate <= now &&
                       p.Period.EndDate >= now)
            .OrderByDescending(p => p.Discount.Value)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Promotion>> GetOverlappingPromotionsAsync(
        Guid gameId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(p => p.GameId == gameId &&
                       p.Period.StartDate < endDate &&
                       startDate < p.Period.EndDate)
            .ToListAsync(cancellationToken);
    }
}