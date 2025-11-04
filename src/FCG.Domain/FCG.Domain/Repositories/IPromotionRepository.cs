using FCG.Domain.Entities;

namespace FCG.Domain.Repositories;

public interface IPromotionRepository : IRepository<Promotion>
{
    Task<IEnumerable<Promotion>> GetActivePromotionsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Promotion>> GetPromotionsByGameAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<Promotion?> GetActivePromotionForGameAsync(Guid gameId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Promotion>> GetOverlappingPromotionsAsync(Guid gameId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}