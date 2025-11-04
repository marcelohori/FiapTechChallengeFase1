using FCG.Domain.Entities;
using FCG.Domain.Enums;
using FCG.Domain.Repositories;
using FCG.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly FcgDbContext _context;
    private readonly DbSet<User> _dbSet;

    public UserRepository(FcgDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<User>();
    }

    // Adiciona e retorna o próprio usuário
    public async Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(user, cancellationToken);
        return user;
    }

    // Retorna usuário por ID
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.FindAsync(new object[] { id }, cancellationToken);

    // Retorna todos os usuários
    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().ToListAsync(cancellationToken);

    // Atualiza o usuário
    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbSet.Update(user);
        return Task.CompletedTask;
    }

    // Remove o usuário
    public Task DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbSet.Remove(user);
        return Task.CompletedTask;
    }

    // Busca por e-mail (resolvendo o problema do ValueObject Email)
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.ToLower();
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.Value.ToLower() == normalized, cancellationToken);
    }

    // Verifica se já existe o e-mail
    public async Task<bool> ExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.ToLower();
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(u => u.Email.Value.ToLower() == normalized, cancellationToken);
    }

    // Retorna todos os usuários com um papel específico
    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(u => u.Role == role)
            .ToListAsync(cancellationToken);
    }

    // Retorna usuário com seus jogos
    public async Task<User?> GetWithGamesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.Games)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }
}
