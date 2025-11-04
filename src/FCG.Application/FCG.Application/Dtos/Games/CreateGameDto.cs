namespace FCG.Application.DTOs.Games;

public record CreateGameDto(
    string Title,
    string Description,
    string Category,
    decimal Price,
    DateTime ReleaseDate
);