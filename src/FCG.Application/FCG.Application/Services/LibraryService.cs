using FCG.Application.DTOs.Library;
using FCG.Domain.Entities;
using FCG.Domain.Repositories;

namespace FCG.Application.Services;

public class LibraryService
{
    private readonly IUnitOfWork _unitOfWork;

    public LibraryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UserGameDto>> GetUserLibraryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var userGames = await _unitOfWork.UserGames.GetUserGamesAsync(userId, cancellationToken);

        return userGames.Select(ug => new UserGameDto(
            GameId: ug.GameId,
            Title: ug.Game.Title,
            Description: ug.Game.Description,
            Category: ug.Game.Category.ToString(),
            PurchasePrice: ug.PurchasePrice.Amount,
            PurchaseDate: ug.PurchaseDate
        ));
    }

    public async Task AddGameToLibraryAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        
        if (await _unitOfWork.UserGames.UserOwnsGameAsync(userId, gameId, cancellationToken))
        {
            throw new InvalidOperationException("User already owns this game");
        }

        
        var game = await _unitOfWork.Games.GetWithPromotionsAsync(gameId, cancellationToken);

        if (game == null)
            throw new KeyNotFoundException($"Game with ID {gameId} not found");

       
        var purchasePrice = game.GetCurrentPrice();

        
        var userGame = UserGame.Create(userId, gameId, purchasePrice);

        await _unitOfWork.UserGames.AddAsync(userGame, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveGameFromLibraryAsync(Guid userId, Guid gameId, CancellationToken cancellationToken = default)
    {
        var userGame = await _unitOfWork.UserGames.GetUserGameAsync(userId, gameId, cancellationToken);

        if (userGame == null)
            throw new KeyNotFoundException("Game not found in user's library");

        await _unitOfWork.UserGames.DeleteAsync(userGame, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}