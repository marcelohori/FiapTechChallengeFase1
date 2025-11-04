namespace FCG.Domain.ValueObjects;

public sealed class Price : IEquatable<Price>, IComparable<Price>
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Price(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Price Create(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
            throw new ArgumentException("Price cannot be negative", nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        return new Price(amount, currency.ToUpperInvariant());
    }

    public Price ApplyDiscount(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount must be between 0 and 100", nameof(discountPercentage));

        var discountAmount = Amount * (discountPercentage / 100m);
        var newAmount = Amount - discountAmount;

        return new Price(newAmount, Currency);
    }

    public Price Add(Price other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Cannot add prices with different currencies");

        return new Price(Amount + other.Amount, Currency);
    }

    public static Price operator +(Price left, Price right) => left.Add(right);

    public static bool operator >(Price left, Price right) => left.CompareTo(right) > 0;
    public static bool operator <(Price left, Price right) => left.CompareTo(right) < 0;
    public static bool operator >=(Price left, Price right) => left.CompareTo(right) >= 0;
    public static bool operator <=(Price left, Price right) => left.CompareTo(right) <= 0;

    public int CompareTo(Price? other)
    {
        if (other is null) return 1;
        if (Currency != other.Currency)
            throw new InvalidOperationException("Cannot compare prices with different currencies");

        return Amount.CompareTo(other.Amount);
    }

    public bool Equals(Price? other)
    {
        if (other is null) return false;
        return Amount == other.Amount && Currency == other.Currency;
    }

    public override bool Equals(object? obj) => obj is Price price && Equals(price);

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    public override string ToString() => $"{Currency} {Amount:F2}";
}