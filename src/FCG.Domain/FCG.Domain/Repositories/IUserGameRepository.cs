using FCG.Domain.Entities;

namespace FCG.Domain.Repositories;

public interface IUserGameRepository : IRepository<UserGame>
{
    Task<IEnumerable<UserGame>> GetUserGamesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserGame?> GetUserGameAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    Task<bool> UserOwnsGameAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default);
    Task<int> GetUserGameCountAsync(Guid userId, CancellationToken cancellationToken = default);
}