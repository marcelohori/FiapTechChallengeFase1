using System.Data;
using Dapper;
using FCG.Application.DTOs.Library;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace FCG.Infrastructure.Queries;

public class DapperQueries
{
    private readonly string _connectionString;

    public DapperQueries(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found");
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IEnumerable<UserGameDto>> GetUserLibraryOptimizedAsync(Guid userId)
    {
        using var connection = CreateConnection();

        var query = @"
            SELECT 
                g.Id AS GameId,
                g.Title,
                g.Description,
                g.Category,
                ug.PurchasePrice,
                ug.PurchaseDate
            FROM UserGames ug
            INNER JOIN Games g ON ug.GameId = g.Id
            WHERE ug.UserId = @UserId
            ORDER BY ug.PurchaseDate DESC";

        return await connection.QueryAsync<UserGameDto>(query, new { UserId = userId });
    }

    public async Task<int> GetTotalGamesCountAsync()
    {
        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Games WHERE Status = 'Active'");
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users WHERE IsActive = 1");
    }
}