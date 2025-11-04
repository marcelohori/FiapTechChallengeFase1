using FCG.Application.DTOs.Games;
using FCG.Application.Services;
using HotChocolate;
using HotChocolate.Data;
using HotChocolate.Types;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FCG.API.GraphQL;

/// <summary>
/// Define as consultas raiz (Queries) para os Jogos no schema GraphQL.
/// </summary>
[ExtendObjectType(OperationTypeNames.Query)]
public class GameQueries
{
    /// <summary>
    /// Obtém uma lista de jogos com suporte completo a filtros, ordenação e paginação.
    /// </summary>
    [UsePaging]    // Permite paginação (first, after, etc.)
    [UseFiltering] // Permite filtragem dinâmica
    [UseSorting]   // Permite ordenação
    public async Task<IEnumerable<GameDto>> GetGamesAsync(
        [Service] GameService gameService,
        CancellationToken cancellationToken)
    {
        // Idealmente, GameService retornaria IQueryable para que o HotChocolate
        // aplicasse os filtros e ordenações no banco.
        return await gameService.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// Obtém um jogo específico pelo ID.
    /// </summary>
    public async Task<GameDto?> GetGameByIdAsync(
        Guid id,
        [Service] GameService gameService,
        CancellationToken cancellationToken)
    {
        return await gameService.GetByIdAsync(id, cancellationToken);
    }

    public class GraphQLErrorFilter : IErrorFilter
    {
        public IError OnError(IError error)
        {
            Console.WriteLine($"GraphQL Error: {error.Exception?.Message}");
            return error.WithMessage(error.Exception?.Message ?? error.Message);
        }
    }
}
