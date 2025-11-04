using FCG.Domain.Common;
using FCG.Domain.Enums;
using FCG.Domain.ValueObjects;

namespace FCG.Domain.Entities;

public class Game : Entity
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public GameCategory Category { get; private set; }
    public Price Price { get; private set; }
    public DateTime ReleaseDate { get; private set; }
    public GameStatus Status { get; private set; }

    private readonly List<UserGame> _users = new();
    public IReadOnlyCollection<UserGame> Users => _users.AsReadOnly();

    private readonly List<Promotion> _promotions = new();
    public IReadOnlyCollection<Promotion> Promotions => _promotions.AsReadOnly();

    // Constructor for EF Core
    private Game() { }

    private Game(string title, string description, GameCategory category, Price price, DateTime releaseDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));

        Title = title;
        Description = description;
        Category = category;
        Price = price ?? throw new ArgumentNullException(nameof(price));
        ReleaseDate = releaseDate;
        Status = releaseDate > DateTime.UtcNow ? GameStatus.ComingSoon : GameStatus.Active;
    }

    public static Game Create(string title, string description, GameCategory category, decimal price, DateTime releaseDate)
    {
        var priceVO = Price.Create(price);
        return new Game(title, description, category, priceVO, releaseDate);
    }

    public void Update(string title, string description, GameCategory category, decimal price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));

        Title = title;
        Description = description;
        Category = category;
        Price = Price.Create(price);
        MarkAsUpdated();
    }

    public void ChangePrice(decimal newPrice)
    {
        Price = Price.Create(newPrice);
        MarkAsUpdated();
    }

    public void Activate()
    {
        Status = GameStatus.Active;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        Status = GameStatus.Inactive;
        MarkAsUpdated();
    }

    public Price GetCurrentPrice()
    {
        var activePromotion = _promotions
            .Where(p => p.IsActive())
            .OrderByDescending(p => p.Discount.Value)
            .FirstOrDefault();

        return activePromotion != null
            ? Price.ApplyDiscount(activePromotion.Discount.Value)
            : Price;
    }
}