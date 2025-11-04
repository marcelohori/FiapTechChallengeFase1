using FCG.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Unit.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var name = "John Doe";
        var email = "john@example.com";
        var password = "Test@1234";

        // Act
        var user = User.Create(name, email, password);

        // Assert
        user.Should().NotBeNull();
        user.Name.Should().Be(name);
        user.Email.Value.Should().Be(email.ToLowerInvariant());
        user.IsActive.Should().BeTrue();
        user.Role.Should().Be(FCG.Domain.Enums.UserRole.User);
    }

    [Fact]
    public void CreateAdmin_ShouldCreateUserWithAdminRole()
    {
        // Act
        var admin = User.CreateAdmin("Admin", "admin@fiap.com", "Admin@1234");

        // Assert
        admin.Role.Should().Be(FCG.Domain.Enums.UserRole.Admin);
        admin.IsAdmin().Should().BeTrue();
    }

    [Fact]
    public void UpdateProfile_WithValidName_ShouldUpdateName()
    {
        // Arrange
        var user = User.Create("John", "john@test.com", "Test@1234");
        var newName = "John Updated";

        // Act
        user.UpdateProfile(newName);

        // Assert
        user.Name.Should().Be(newName);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ChangePassword_WithCorrectCurrentPassword_ShouldSucceed()
    {
        // Arrange
        var currentPassword = "Test@1234";
        var user = User.Create("John", "john@test.com", currentPassword);
        var newPassword = "NewTest@5678";

        // Act
        user.ChangePassword(currentPassword, newPassword);

        // Assert
        user.VerifyPassword(newPassword).Should().BeTrue();
        user.VerifyPassword(currentPassword).Should().BeFalse();
    }

    [Fact]
    public void ChangePassword_WithIncorrectCurrentPassword_ShouldThrowException()
    {
        // Arrange
        var user = User.Create("John", "john@test.com", "Test@1234");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            user.ChangePassword("WrongPassword@123", "NewTest@5678"));
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveFalse()
    {
        // Arrange
        var user = User.Create("John", "john@test.com", "Test@1234");

        // Act
        user.Deactivate();

        // Assert
        user.IsActive.Should().BeFalse();
    }

    [Fact]
    public void PromoteToAdmin_ShouldChangeRoleToAdmin()
    {
        // Arrange
        var user = User.Create("John", "john@test.com", "Test@1234");

        // Act
        user.PromoteToAdmin();

        // Assert
        user.Role.Should().Be(FCG.Domain.Enums.UserRole.Admin);
        user.IsAdmin().Should().BeTrue();
    }
}