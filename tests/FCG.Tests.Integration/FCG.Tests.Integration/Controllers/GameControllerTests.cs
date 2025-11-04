using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FCG.Application.DTOs.Auth;
using FCG.Application.DTOs.Games;
using FCG.Tests.Integration.WebApplicationFactory;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Integration.Controllers;

public class GamesControllerTests : IClassFixture<FcgWebApplicationFactory>
{
    private readonly HttpClient _client;

    public GamesControllerTests(FcgWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var loginDto = new LoginDto("admin@fiap.com.br", "Admin@2024!");
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        return result!.Token;
    }

    [Fact]
    public async Task GetAll_ShouldReturnGames()
    {
        // Act
        var response = await _client.GetAsync("/api/games");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var games = await response.Content.ReadFromJsonAsync<IEnumerable<GameDto>>();
        games.Should().NotBeNull();
        games.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Create_WithAdminToken_ShouldReturn201Created()
    {
        // Arrange
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var dto = new CreateGameDto(
            Title: "New Test Game",
            Description: "A new test game for integration testing",
            Category: "Programming",
            Price: 79.90m,
            ReleaseDate: DateTime.UtcNow.AddDays(10));

        // Act
        var response = await _client.PostAsJsonAsync("/api/games", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<GameDto>();
        result.Should().NotBeNull();
        result!.Title.Should().Be(dto.Title);
        result.Price.Should().Be(dto.Price);
    }

    [Fact]
    public async Task Create_WithoutToken_ShouldReturn401Unauthorized()
    {
        // Arrange
        var dto = new CreateGameDto(
            Title: "Unauthorized Game",
            Description: "Should not be created",
            Category: "Programming",
            Price: 49.90m,
            ReleaseDate: DateTime.UtcNow);

        // Act
        var response = await _client.PostAsJsonAsync("/api/games", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Search_WithQuery_ShouldReturnMatchingGames()
    {
        // Act
        var response = await _client.GetAsync("/api/games/search?query=algorithm");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var games = await response.Content.ReadFromJsonAsync<IEnumerable<GameDto>>();
        games.Should().NotBeNull();
        games.Should().Contain(g => g.Title.ToLower().Contains("algorithm"));
    }
}