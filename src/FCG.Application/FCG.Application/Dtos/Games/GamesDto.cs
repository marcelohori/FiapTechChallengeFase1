namespace FCG.Application.DTOs.Games;

public record GameDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    decimal Price,
    decimal? DiscountedPrice,
    string Currency,
    DateTime ReleaseDate,
    string Status,
    bool HasActivePromotion,
    DateTime CreatedAt
);