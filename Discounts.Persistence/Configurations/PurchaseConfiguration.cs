using Discounts.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Discounts.Persistence.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(x => x.Status)
            .IsRequired();
        builder.Property(x => x.PurchasedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
        builder.Property(x => x.UpdatedAt)
            .HasColumnType("datetime2");

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(u => u.Purchases)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Discount)
            .WithMany(d => d.Purchases)
            .HasForeignKey(x => x.DiscountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
