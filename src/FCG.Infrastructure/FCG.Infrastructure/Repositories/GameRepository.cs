using FCG.Domain.Entities;
using FCG.Domain.Enums;
using FCG.Domain.Repositories;
using FCG.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Repositories;

public class GameRepository : Repository<Game>, IGameRepository
{
    public GameRepository(FcgDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Game>> GetByCategoryAsync(GameCategory category, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(g => g.Category == category && g.Status == GameStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Game>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var term = searchTerm.ToLower();
        return await _dbSet
            .Where(g => g.Status == GameStatus.Active &&
                       (g.Title.ToLower().Contains(term) ||
                        g.Description.ToLower().Contains(term)))
            .ToListAsync(cancellationToken);
    }

    public async Task<Game?> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(g => g.Title.ToLower() == title.ToLower(), cancellationToken);
    }

    public async Task<IEnumerable<Game>> GetActiveGamesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(g => g.Status == GameStatus.Active)
            .Include(g => g.Promotions)
            .ToListAsync(cancellationToken);
    }

    public async Task<Game?> GetWithPromotionsAsync(Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Promotions)
            .FirstOrDefaultAsync(g => g.Id == gameId, cancellationToken);
    }

    public async Task<IEnumerable<Game>> GetGamesWithActivePromotionsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Include(g => g.Promotions)
            .Where(g => g.Status == GameStatus.Active &&
                       g.Promotions.Any(p => p.Period.StartDate <= now && p.Period.EndDate >= now))
            .ToListAsync(cancellationToken);
    }
}