using FCG.Domain.Entities;
using FCG.Domain.Repositories;
using FCG.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Repositories;

public class UserGameRepository : Repository<UserGame>, IUserGameRepository
{
    public UserGameRepository(FcgDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<UserGame>> GetUserGamesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ug => ug.Game)
            .Where(ug => ug.UserId == userId)
            .OrderByDescending(ug => ug.PurchaseDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserGame?> GetUserGameAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(ug => ug.Game)
            .FirstOrDefaultAsync(ug => ug.UserId == userId && ug.GameId == gameId, cancellationToken);
    }

    public async Task<bool> UserOwnsGameAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(ug => ug.UserId == userId && ug.GameId == gameId, cancellationToken);
    }

    public async Task<int> GetUserGameCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(ug => ug.UserId == userId, cancellationToken);
    }
}