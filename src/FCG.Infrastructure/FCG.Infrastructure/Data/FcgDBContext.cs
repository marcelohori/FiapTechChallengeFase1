using FCG.Domain.Entities;
using FCG.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace FCG.Infrastructure.Data;

public class FcgDbContext : DbContext
{
    public FcgDbContext(DbContextOptions<FcgDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<UserGame> UserGames => Set<UserGame>();
    public DbSet<Promotion> Promotions => Set<Promotion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurações via classes separadas
        modelBuilder.ApplyConfiguration(new Infrastructure.Persistence.Configurations.UserConfiguration());
        modelBuilder.ApplyConfiguration(new GameConfiguration());
        modelBuilder.ApplyConfiguration(new UserGameConfiguration());
        modelBuilder.ApplyConfiguration(new PromotionConfiguration());
    }
}
