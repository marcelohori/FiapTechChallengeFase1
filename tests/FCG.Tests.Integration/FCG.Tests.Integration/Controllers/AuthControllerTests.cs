using System.Net;
using System.Net.Http.Json;
using FCG.Application.DTOs.Auth;
using FCG.Tests.Integration.WebApplicationFactory;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Integration.Controllers;

public class AuthControllerTests : IClassFixture<FcgWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(FcgWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturn201Created()
    {
        // Arrange
        var dto = new RegisterUserDto(
            Name: "Test User",
            Email: "testuser@example.com",
            Password: "Test@1234");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        result.Should().NotBeNull();
        result!.Email.Should().Be(dto.Email.ToLowerInvariant());
        result.Name.Should().Be(dto.Name);
        result.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_WithExistingEmail_ShouldReturn400BadRequest()
    {
        // Arrange
        var dto = new RegisterUserDto(
            Name: "Admin User",
            Email: "admin@fiap.com.br", // Email already seeded
            Password: "Test@1234");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturn200OK()
    {
        // Arrange
        var dto = new LoginDto(
            Email: "admin@fiap.com.br",
            Password: "Admin@2024!");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        result.Should().NotBeNull();
        result!.Token.Should().NotBeNullOrEmpty();
        result.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturn401Unauthorized()
    {
        // Arrange
        var dto = new LoginDto(
            Email: "admin@fiap.com.br",
            Password: "WrongPassword@123");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}