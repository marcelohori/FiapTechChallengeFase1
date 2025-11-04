using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FCG.Application.DTOs.Auth;
using FCG.Application.DTOs.Library;
using FCG.Tests.Integration.WebApplicationFactory;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Integration.Controllers;

public class LibraryControllerTests : IClassFixture<FcgWebApplicationFactory>
{
    private readonly HttpClient _client;

    public LibraryControllerTests(FcgWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<(string Token, Guid UserId)> RegisterAndLoginAsync()
    {
        var registerDto = new RegisterUserDto(
            Name: "Library Test User",
            Email: $"librarytest{Guid.NewGuid()}@example.com",
            Password: "Test@1234");

        var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        return (result!.Token, Guid.NewGuid()); // In real scenario, extract from token
    }

    [Fact]
    public async Task GetLibrary_WithoutToken_ShouldReturn401Unauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/library");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetLibrary_WithValidToken_ShouldReturnEmptyLibrary()
    {
        // Arrange
        var (token, _) = await RegisterAndLoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/library");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var library = await response.Content.ReadFromJsonAsync<IEnumerable<UserGameDto>>();
        library.Should().NotBeNull();
        library.Should().BeEmpty();
    }

    [Fact]
    public async Task AddGame_WithValidToken_ShouldReturn201Created()
    {
        // Arrange
        var (token, _) = await RegisterAndLoginAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Get a game ID first
        var gamesResponse = await _client.GetAsync("/api/games");
        var games = await gamesResponse.Content.ReadFromJsonAsync<IEnumerable<FCG.Application.DTOs.Games.GameDto>>();
        var gameId = games!.First().Id;

        // Act
        var response = await _client.PostAsync($"/api/library/{gameId}", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}