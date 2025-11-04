namespace FCG.Application.DTOs.Games;

public record UpdateGameDto(
    string Title,
    string Description,
    string Category,
    decimal Price
);