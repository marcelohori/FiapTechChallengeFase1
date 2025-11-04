using FCG.Domain.Repositories;
using FCG.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace FCG.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly FcgDbContext _context;
    private IDbContextTransaction? _transaction;

    public IUserRepository Users { get; }
    public IGameRepository Games { get; }
    public IUserGameRepository UserGames { get; }
    public IPromotionRepository Promotions { get; }

    public UnitOfWork(FcgDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Games = new GameRepository(context);
        UserGames = new UserGameRepository(context);
        Promotions = new PromotionRepository(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction?.CommitAsync(cancellationToken)!;
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}