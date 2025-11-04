using FCG.Application.DTOs.Games;
using FCG.Domain.Entities;
using FCG.Domain.Enums;
using FCG.Domain.Repositories;

namespace FCG.Application.Services;

public class GameService
{
    private readonly IUnitOfWork _unitOfWork;

    public GameService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GameDto> CreateAsync(CreateGameDto dto, CancellationToken cancellationToken = default)
    {
        
        if (!Enum.TryParse<GameCategory>(dto.Category, true, out var category))
        {
            throw new ArgumentException($"Invalid category: {dto.Category}");
        }

       
        var game = Game.Create(dto.Title, dto.Description, category, dto.Price, dto.ReleaseDate);

        await _unitOfWork.Games.AddAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(game);
    }

    public async Task<GameDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetWithPromotionsAsync(id, cancellationToken);

        return game == null ? null : MapToDto(game);
    }

    public async Task<IEnumerable<GameDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var games = await _unitOfWork.Games.GetActiveGamesAsync(cancellationToken);

        return games.Select(MapToDto);
    }

    public async Task<IEnumerable<GameDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var games = await _unitOfWork.Games.SearchAsync(searchTerm, cancellationToken);

        return games.Select(MapToDto);
    }

    public async Task<GameDto> UpdateAsync(Guid id, UpdateGameDto dto, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetByIdAsync(id, cancellationToken);

        if (game == null)
            throw new KeyNotFoundException($"Game with ID {id} not found");

        if (!Enum.TryParse<GameCategory>(dto.Category, true, out var category))
        {
            throw new ArgumentException($"Invalid category: {dto.Category}");
        }

        game.Update(dto.Title, dto.Description, category, dto.Price);

        await _unitOfWork.Games.UpdateAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(game);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var game = await _unitOfWork.Games.GetByIdAsync(id, cancellationToken);

        if (game == null)
            throw new KeyNotFoundException($"Game with ID {id} not found");

        await _unitOfWork.Games.DeleteAsync(game, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private GameDto MapToDto(Game game)
    {
        var currentPrice = game.GetCurrentPrice();
        var hasActivePromotion = currentPrice.Amount < game.Price.Amount;

        return new GameDto(
            Id: game.Id,
            Title: game.Title,
            Description: game.Description,
            Category: game.Category.ToString(),
            Price: game.Price.Amount,
            DiscountedPrice: hasActivePromotion ? currentPrice.Amount : null,
            Currency: game.Price.Currency,
            ReleaseDate: game.ReleaseDate,
            Status: game.Status.ToString(),
            HasActivePromotion: hasActivePromotion,
            CreatedAt: game.CreatedAt
        );
    }
}