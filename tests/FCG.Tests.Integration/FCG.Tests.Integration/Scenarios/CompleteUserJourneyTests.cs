using System.Net.Http.Headers;
using System.Net.Http.Json;
using FCG.Application.DTOs.Auth;
using FCG.Application.DTOs.Games;
using FCG.Application.DTOs.Library;
using FCG.Tests.Integration.WebApplicationFactory;
using FluentAssertions;
using Xunit;

namespace FCG.Tests.Integration.Scenarios;

/// <summary>
/// BDD-style tests for complete user journeys
/// </summary>
public class CompleteUserJourneyTests : IClassFixture<FcgWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CompleteUserJourneyTests(FcgWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Scenario_UserRegistersLoginsBuysGameAndViewsLibrary()
    {
        // Given: A new user wants to register
        var registerDto = new RegisterUserDto(
            Name: "Journey Test User",
            Email: $"journey{Guid.NewGuid()}@example.com",
            Password: "Journey@1234");

        // When: User registers
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        registerResponse.EnsureSuccessStatusCode();

        var authResult = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        authResult.Should().NotBeNull();
        var token = authResult!.Token;

        // Then: User should have a valid token
        token.Should().NotBeNullOrEmpty();

        // And: User sets authorization header
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // When: User views available games
        var gamesResponse = await _client.GetAsync("/api/games");
        gamesResponse.EnsureSuccessStatusCode();

        var games = await gamesResponse.Content.ReadFromJsonAsync<IEnumerable<GameDto>>();
        games.Should().NotBeEmpty();

        // And: User selects first game
        var selectedGame = games!.First();

        // When: User adds game to library (purchase)
        var purchaseResponse = await _client.PostAsync($"/api/library/{selectedGame.Id}", null);
        purchaseResponse.EnsureSuccessStatusCode();

        // Then: Purchase should succeed
        purchaseResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);

        // When: User views their library
        var libraryResponse = await _client.GetAsync("/api/library");
        libraryResponse.EnsureSuccessStatusCode();

        var library = await libraryResponse.Content.ReadFromJsonAsync<IEnumerable<UserGameDto>>();

        // Then: Library should contain the purchased game
        library.Should().NotBeEmpty();
        library.Should().ContainSingle();
        library!.First().GameId.Should().Be(selectedGame.Id);
        library.First().Title.Should().Be(selectedGame.Title);
    }

    [Fact]
    public async Task Scenario_AdminCreatesPromotionAndUserSeesDiscount()
    {
        // Given: Admin is logged in
        var adminLoginDto = new LoginDto("admin@fiap.com.br", "Admin@2024!");
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", adminLoginDto);
        var adminAuth = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        var adminToken = adminAuth!.Token;

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        // When: Admin gets available games
        var gamesResponse = await _client.GetAsync("/api/games");
        var games = await gamesResponse.Content.ReadFromJsonAsync<IEnumerable<GameDto>>();
        var targetGame = games!.First();
        var originalPrice = targetGame.Price;

        // And: Admin creates a 30% promotion
        var promotionDto = new FCG.Application.DTOs.Promotions.CreatePromotionDto(
            GameId: targetGame.Id,
            DiscountPercentage: 30m,
            StartDate: DateTime.UtcNow.AddDays(-1),
            EndDate: DateTime.UtcNow.AddDays(7),
            Description: "Test Promotion");

        var promotionResponse = await _client.PostAsJsonAsync("/api/promotions", promotionDto);
        promotionResponse.EnsureSuccessStatusCode();

        // When: User views games (no auth needed)
        _client.DefaultRequestHeaders.Authorization = null;
        var userGamesResponse = await _client.GetAsync("/api/games");
        var userGames = await userGamesResponse.Content.ReadFromJsonAsync<IEnumerable<GameDto>>();

        // Then: User should see the discounted price
        var gameWithPromotion = userGames!.FirstOrDefault(g => g.Id == targetGame.Id);
        gameWithPromotion.Should().NotBeNull();
        gameWithPromotion!.HasActivePromotion.Should().BeTrue();
        gameWithPromotion.DiscountedPrice.Should().NotBeNull();
        gameWithPromotion.DiscountedPrice.Should().BeLessThan(originalPrice);
    }
}