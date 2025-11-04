using FCG.Domain.Common;
using FCG.Domain.ValueObjects;

namespace FCG.Domain.Entities;

public class UserGame : Entity
{
    public Guid UserId { get; private set; }
    public User User { get; private set; }

    public Guid GameId { get; private set; }
    public Game Game { get; private set; }

    public Price PurchasePrice { get; private set; }
    public DateTime PurchaseDate { get; private set; }

    // Constructor for EF Core
    private UserGame() { }

    private UserGame(Guid userId, Guid gameId, Price purchasePrice)
    {
        UserId = userId;
        GameId = gameId;
        PurchasePrice = purchasePrice ?? throw new ArgumentNullException(nameof(purchasePrice));
        PurchaseDate = DateTime.UtcNow;
    }

    public static UserGame Create(Guid userId, Guid gameId, Price purchasePrice)
    {
        return new UserGame(userId, gameId, purchasePrice);
    }
}