using FCG.Domain.Entities;
using FCG.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Unit.Domain.Entities;

public class GameTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateGame()
    {
        // Arrange
        var title = "Test Game";
        var description = "A test game description";
        var category = GameCategory.Programming;
        var price = 49.90m;
        var releaseDate = DateTime.UtcNow.AddDays(-10);

        // Act
        var game = Game.Create(title, description, category, price, releaseDate);

        // Assert
        game.Should().NotBeNull();
        game.Title.Should().Be(title);
        game.Description.Should().Be(description);
        game.Category.Should().Be(category);
        game.Price.Amount.Should().Be(price);
        game.Status.Should().Be(GameStatus.Active);
    }

    [Fact]
    public void Create_WithFutureReleaseDate_ShouldSetStatusComingSoon()
    {
        // Arrange
        var releaseDate = DateTime.UtcNow.AddDays(30);

        // Act
        var game = Game.Create("Future Game", "Description", GameCategory.Programming, 59.90m, releaseDate);

        // Assert
        game.Status.Should().Be(GameStatus.ComingSoon);
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateGame()
    {
        // Arrange
        var game = Game.Create("Old Title", "Old Description", GameCategory.Programming, 49.90m, DateTime.UtcNow);
        var newTitle = "New Title";
        var newPrice = 59.90m;

        // Act
        game.Update(newTitle, "New Description", GameCategory.Algorithms, newPrice);

        // Assert
        game.Title.Should().Be(newTitle);
        game.Price.Amount.Should().Be(newPrice);
        game.Category.Should().Be(GameCategory.Algorithms);
        game.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Activate_ShouldSetStatusActive()
    {
        // Arrange
        var game = Game.Create("Test", "Description", GameCategory.Programming, 49.90m, DateTime.UtcNow);
        game.Deactivate();

        // Act
        game.Activate();

        // Assert
        game.Status.Should().Be(GameStatus.Active);
    }

    [Fact]
    public void Deactivate_ShouldSetStatusInactive()
    {
        // Arrange
        var game = Game.Create("Test", "Description", GameCategory.Programming, 49.90m, DateTime.UtcNow);

        // Act
        game.Deactivate();

        // Assert
        game.Status.Should().Be(GameStatus.Inactive);
    }
}
