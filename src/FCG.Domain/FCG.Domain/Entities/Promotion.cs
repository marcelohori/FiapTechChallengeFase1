using FCG.Domain.Common;
using FCG.Domain.ValueObjects;

namespace FCG.Domain.Entities;

public class Promotion : Entity
{
    public Guid GameId { get; private set; }
    public Game Game { get; private set; }

    public DiscountPercentage Discount { get; private set; }
    public DateRange Period { get; private set; }
    public string Description { get; private set; }

    // Constructor for EF Core
    private Promotion() { }

    private Promotion(Guid gameId, DiscountPercentage discount, DateRange period, string description)
    {
        GameId = gameId;
        Discount = discount ?? throw new ArgumentNullException(nameof(discount));
        Period = period ?? throw new ArgumentNullException(nameof(period));
        Description = description ?? string.Empty;
    }

    public static Promotion Create(Guid gameId, decimal discountPercentage, DateTime startDate, DateTime endDate, string description = "")
    {
        var discount = DiscountPercentage.Create(discountPercentage);
        var period = DateRange.Create(startDate, endDate);

        return new Promotion(gameId, discount, period, description);
    }

    public bool IsActive(DateTime? date = null)
    {
        return Period.IsActive(date);
    }

    public void UpdateDiscount(decimal newDiscount)
    {
        Discount = DiscountPercentage.Create(newDiscount);
        MarkAsUpdated();
    }

    public void ExtendPeriod(DateTime newEndDate)
    {
        if (newEndDate <= Period.EndDate)
            throw new ArgumentException("New end date must be after current end date");

        Period = DateRange.Create(Period.StartDate, newEndDate);
        MarkAsUpdated();
    }
}