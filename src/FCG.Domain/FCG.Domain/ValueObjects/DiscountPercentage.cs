namespace FCG.Domain.ValueObjects;

public sealed class DiscountPercentage : IEquatable<DiscountPercentage>
{
    public decimal Value { get; }

    private DiscountPercentage(decimal value)
    {
        Value = value;
    }

    public static DiscountPercentage Create(decimal percentage)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100", nameof(percentage));

        return new DiscountPercentage(percentage);
    }

    public bool Equals(DiscountPercentage? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => obj is DiscountPercentage discount && Equals(discount);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => $"{Value}%";

    public static implicit operator decimal(DiscountPercentage discount) => discount.Value;
}