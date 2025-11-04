namespace FCG.Domain.Events;

public class GameAddedToLibraryEvent : DomainEvent
{
    public Guid UserId { get; }
    public Guid GameId { get; }
    public decimal PurchasePrice { get; }

    public GameAddedToLibraryEvent(Guid userId, Guid gameId, decimal purchasePrice)
    {
        UserId = userId;
        GameId = gameId;
        PurchasePrice = purchasePrice;
    }
}