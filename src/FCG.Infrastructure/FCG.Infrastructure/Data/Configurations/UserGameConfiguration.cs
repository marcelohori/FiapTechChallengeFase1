using FCG.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Data.Configurations;

public class UserGameConfiguration : IEntityTypeConfiguration<UserGame>
{
    public void Configure(EntityTypeBuilder<UserGame> builder)
    {
        builder.ToTable("UserGames");

        builder.HasKey(ug => ug.Id);

        builder.Property(ug => ug.UserId)
            .IsRequired();

        builder.Property(ug => ug.GameId)
            .IsRequired();

        builder.HasIndex(ug => new { ug.UserId, ug.GameId })
            .IsUnique();

        builder.OwnsOne(ug => ug.PurchasePrice, price =>
        {
            price.Property(p => p.Amount)
                .IsRequired()
                .HasColumnName("PurchasePrice")
                .HasColumnType("decimal(18,2)");

            price.Property(p => p.Currency)
                .IsRequired()
                .HasColumnName("PurchaseCurrency")
                .HasMaxLength(3)
                .HasDefaultValue("BRL");
        });

        builder.Property(ug => ug.PurchaseDate)
            .IsRequired();

        builder.Property(ug => ug.CreatedAt)
            .IsRequired();

        builder.HasOne(ug => ug.User)
            .WithMany(u => u.Games)
            .HasForeignKey(ug => ug.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ug => ug.Game)
            .WithMany(g => g.Users)
            .HasForeignKey(ug => ug.GameId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
