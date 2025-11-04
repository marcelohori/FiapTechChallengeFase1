using FCG.Domain.Entities;
using FCG.Domain.Enums;

namespace FCG.Domain.Repositories;

public interface IGameRepository : IRepository<Game>
{
    Task<IEnumerable<Game>> GetByCategoryAsync(GameCategory category, CancellationToken cancellationToken = default);
    Task<IEnumerable<Game>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<Game?> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
    Task<IEnumerable<Game>> GetActiveGamesAsync(CancellationToken cancellationToken = default);
    Task<Game?> GetWithPromotionsAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Game>> GetGamesWithActivePromotionsAsync(CancellationToken cancellationToken = default);
}