using FCG.Application.DTOs.Promotions;
using FCG.Domain.Entities;
using FCG.Domain.Repositories;

namespace FCG.Application.Services;

public class PromotionService
{
    private readonly IUnitOfWork _unitOfWork;

    public PromotionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PromotionDto> CreateAsync(CreatePromotionDto dto, CancellationToken cancellationToken = default)
    {
        
        var game = await _unitOfWork.Games.GetByIdAsync(dto.GameId, cancellationToken);

        if (game == null)
            throw new KeyNotFoundException($"Game with ID {dto.GameId} not found");

        
        var overlapping = await _unitOfWork.Promotions.GetOverlappingPromotionsAsync(
            dto.GameId, dto.StartDate, dto.EndDate, cancellationToken);

        if (overlapping.Any())
        {
            throw new InvalidOperationException("There is already a promotion for this game in the specified period");
        }

       
        var promotion = Promotion.Create(
            dto.GameId, dto.DiscountPercentage, dto.StartDate, dto.EndDate, dto.Description);

        await _unitOfWork.Promotions.AddAsync(promotion, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(promotion, game.Title);
    }

    public async Task<IEnumerable<PromotionDto>> GetActivePromotionsAsync(CancellationToken cancellationToken = default)
    {
        var promotions = await _unitOfWork.Promotions.GetActivePromotionsAsync(cancellationToken);

        return promotions.Select(p => MapToDto(p, p.Game.Title));
    }

    public async Task<PromotionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var promotion = await _unitOfWork.Promotions.GetByIdAsync(id, cancellationToken);

        return promotion == null ? null : MapToDto(promotion, promotion.Game.Title);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var promotion = await _unitOfWork.Promotions.GetByIdAsync(id, cancellationToken);

        if (promotion == null)
            throw new KeyNotFoundException($"Promotion with ID {id} not found");

        await _unitOfWork.Promotions.DeleteAsync(promotion, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private PromotionDto MapToDto(Promotion promotion, string gameTitle)
    {
        return new PromotionDto(
            Id: promotion.Id,
            GameId: promotion.GameId,
            GameTitle: gameTitle,
            DiscountPercentage: promotion.Discount.Value,
            StartDate: promotion.Period.StartDate,
            EndDate: promotion.Period.EndDate,
            Description: promotion.Description,
            IsActive: promotion.IsActive()
        );
    }
}