namespace FCG.Application.DTOs.Promotions;

public record CreatePromotionDto(
    Guid GameId,
    decimal DiscountPercentage,
    DateTime StartDate,
    DateTime EndDate,
    string Description
);