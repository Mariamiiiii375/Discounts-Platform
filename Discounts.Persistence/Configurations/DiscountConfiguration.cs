using Discounts.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Discounts.Persistence.Configurations;

public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);
        
        builder.Property(x => x.ImageUrl)
            .HasMaxLength(500);
        
        builder.Property(x => x.OriginalPrice).IsRequired().HasPrecision(18, 2);
        
        builder.Property(x => x.DiscountedPrice).IsRequired()
            .HasPrecision(18, 2);
        
        builder.Property(x => x.NumberOfCoupons)
            .IsRequired();
        
        builder.Property(x => x.Terms)
            .HasMaxLength(1000);
        
        builder.Property(x => x.Status)
            .IsRequired();
        
        builder.Property(x => x.RejectionReason)
            .HasMaxLength(500);

        builder.Property(x => x.ValidUntil).IsRequired()
            .HasColumnType("datetime2");
        
        builder.Property(x => x.CanEditUntil)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
        
        builder.Property(x => x.UpdatedAt)
            .HasColumnType("datetime2");

        builder.HasOne(x => x.Category)
            .WithMany(c => c.Discounts)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Merchant)
            .WithMany(m => m.Discounts)
            .HasForeignKey(x => x.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
