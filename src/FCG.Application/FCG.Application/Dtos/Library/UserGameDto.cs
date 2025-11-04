namespace FCG.Application.DTOs.Library;

public record UserGameDto(
    Guid GameId,
    string Title,
    string Description,
    string Category,
    decimal PurchasePrice,
    DateTime PurchaseDate
);