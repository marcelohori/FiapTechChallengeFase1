using FCG.Application.DTOs.Auth;
using FCG.Application.Interfaces;
using FCG.Application.Services;
using FCG.Domain.Entities;
using FCG.Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace FCG.Tests.Unit.Application.Services;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IJwtTokenService> _jwtServiceMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _jwtServiceMock = new Mock<IJwtTokenService>();
        _authService = new AuthService(_unitOfWorkMock.Object, _jwtServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldCreateUserAndReturnToken()
    {
        // Arrange
        var dto = new RegisterUserDto("John Doe", "john@test.com", "Test@1234");
        var userRepoMock = new Mock<IUserRepository>();

        userRepoMock.Setup(x => x.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _unitOfWorkMock.Setup(x => x.Users).Returns(userRepoMock.Object);
        _jwtServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>())).Returns("fake-token");
        _jwtServiceMock.Setup(x => x.GetTokenExpiration()).Returns(DateTime.UtcNow.AddHours(1));

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("fake-token");
        result.Email.Should().Be(dto.Email.ToLowerInvariant());
        result.Name.Should().Be(dto.Name);
        result.Role.Should().Be("User");

        userRepoMock.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldThrowException()
    {
        // Arrange
        var dto = new RegisterUserDto("John Doe", "existing@test.com", "Test@1234");
        var userRepoMock = new Mock<IUserRepository>();

        userRepoMock.Setup(x => x.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _unitOfWorkMock.Setup(x => x.Users).Returns(userRepoMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var dto = new LoginDto("john@test.com", "Test@1234");
        var user = User.Create("John Doe", "john@test.com", "Test@1234");
        var userRepoMock = new Mock<IUserRepository>();

        userRepoMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(x => x.Users).Returns(userRepoMock.Object);
        _jwtServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>())).Returns("fake-token");
        _jwtServiceMock.Setup(x => x.GetTokenExpiration()).Returns(DateTime.UtcNow.AddHours(1));

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("fake-token");
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var dto = new LoginDto("john@test.com", "WrongPassword@123");
        var user = User.Create("John Doe", "john@test.com", "Test@1234");
        var userRepoMock = new Mock<IUserRepository>();

        userRepoMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(x => x.Users).Returns(userRepoMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authService.LoginAsync(dto));
    }
}