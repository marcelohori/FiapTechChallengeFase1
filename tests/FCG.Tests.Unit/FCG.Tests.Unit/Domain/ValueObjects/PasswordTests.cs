using FCG.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Unit.Domain.ValueObjects;

public class PasswordTests
{
    [Fact]
    public void Create_WithValidPassword_ShouldHashPassword()
    {
        // Arrange
        var plainPassword = "Test@1234";

        // Act
        var password = Password.CreateFromPlain(plainPassword);

        // Assert
        password.Should().NotBeNull();
        password.HashedValue.Should().NotBe(plainPassword);
        password.HashedValue.Should().StartWith("$2");
    }

    [Theory]
    [InlineData("short")] // Too short
    [InlineData("NoNumbers@")] // No numbers
    [InlineData("nospecial1")] // No special chars
    [InlineData("NOLOWERCASE1@")] // No lowercase
    [InlineData("nouppercase1@")] // No uppercase
    public void Create_WithInvalidPassword_ShouldThrowArgumentException(string password)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Password.CreateFromPlain(password));
    }

    [Fact]
    public void Verify_WithCorrectPassword_ShouldReturnTrue()
    {
        // Arrange
        var plainPassword = "Test@1234";
        var password = Password.CreateFromPlain(plainPassword);

        // Act
        var result = password.Verify(plainPassword);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Verify_WithIncorrectPassword_ShouldReturnFalse()
    {
        // Arrange
        var plainPassword = "Test@1234";
        var password = Password.CreateFromPlain(plainPassword);

        // Act
        var result = password.Verify("Wrong@1234");

        // Assert
        result.Should().BeFalse();
    }
}