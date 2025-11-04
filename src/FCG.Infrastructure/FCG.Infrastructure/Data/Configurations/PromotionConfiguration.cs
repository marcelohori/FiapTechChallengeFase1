using FCG.Domain.Entities;
using FCG.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure.Data.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.GameId)
            .IsRequired();

        builder.Property(p => p.Discount)
            .IsRequired()
            .HasConversion(
                discount => discount.Value,
                value => DiscountPercentage.Create(value))
            .HasColumnType("decimal(5,2)");

        builder.OwnsOne(p => p.Period, period =>
        {
            period.Property(d => d.StartDate)
                .IsRequired()
                .HasColumnName("StartDate");

            period.Property(d => d.EndDate)
                .IsRequired()
                .HasColumnName("EndDate");
        });

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        builder.HasOne(p => p.Game)
            .WithMany(g => g.Promotions)
            .HasForeignKey(p => p.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.GameId, p.CreatedAt });
    }
}