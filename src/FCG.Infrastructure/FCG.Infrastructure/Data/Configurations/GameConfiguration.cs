using FCG.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(g => g.Title)
            .IsUnique();

        builder.Property(g => g.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(g => g.Category)
            .IsRequired()
            .HasConversion<string>();

        builder.OwnsOne(g => g.Price, price =>
        {
            price.Property(p => p.Amount)
                .IsRequired()
                .HasColumnName("Price")
                .HasColumnType("decimal(18,2)");

            price.Property(p => p.Currency)
                .IsRequired()
                .HasColumnName("Currency")
                .HasMaxLength(3)
                .HasDefaultValue("BRL");
        });

        builder.Property(g => g.ReleaseDate)
            .IsRequired();

        builder.Property(g => g.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(g => g.CreatedAt)
            .IsRequired();

        builder.Property(g => g.UpdatedAt);

        builder.HasMany(g => g.Users)
            .WithOne(ug => ug.Game)
            .HasForeignKey(ug => ug.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(g => g.Promotions)
            .WithOne(p => p.Game)
            .HasForeignKey(p => p.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}