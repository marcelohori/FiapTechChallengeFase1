using FCG.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Unit.Domain.ValueObjects;

public class PriceTests
{
    [Fact]
    public void Create_WithValidAmount_ShouldSucceed()
    {
        // Act
        var price = Price.Create(49.90m);

        // Assert
        price.Amount.Should().Be(49.90m);
        price.Currency.Should().Be("BRL");
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Price.Create(-10m));
    }

    [Theory]
    [InlineData(100, 10, 90)]
    [InlineData(50, 20, 40)]
    [InlineData(75, 50, 37.5)]
    public void ApplyDiscount_ShouldCalculateCorrectly(decimal amount, decimal discount, decimal expected)
    {
        // Arrange
        var price = Price.Create(amount);

        // Act
        var discountedPrice = price.ApplyDiscount(discount);

        // Assert
        discountedPrice.Amount.Should().Be(expected);
    }

    [Fact]
    public void ApplyDiscount_WithInvalidPercentage_ShouldThrowArgumentException()
    {
        // Arrange
        var price = Price.Create(100m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => price.ApplyDiscount(150));
    }

    [Fact]
    public void Add_WithSameCurrency_ShouldSucceed()
    {
        // Arrange
        var price1 = Price.Create(10m, "BRL");
        var price2 = Price.Create(20m, "BRL");

        // Act
        var result = price1 + price2;

        // Assert
        result.Amount.Should().Be(30m);
    }

    [Fact]
    public void Add_WithDifferentCurrency_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var price1 = Price.Create(10m, "BRL");
        var price2 = Price.Create(20m, "USD");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => price1 + price2);
    }
}