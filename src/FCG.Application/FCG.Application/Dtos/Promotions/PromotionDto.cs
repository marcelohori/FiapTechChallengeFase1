namespace FCG.Application.DTOs.Promotions;

public record PromotionDto(
    Guid Id,
    Guid GameId,
    string GameTitle,
    decimal DiscountPercentage,
    DateTime StartDate,
    DateTime EndDate,
    string Description,
    bool IsActive
);