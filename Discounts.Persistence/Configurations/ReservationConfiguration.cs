using Discounts.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Discounts.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CreatedAt)
        .IsRequired()
        .HasColumnType("datetime2");
    builder.Property(x => x.UpdatedAt)
        .HasColumnType("datetime2");

        builder.Property(x => x.ReservedAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(x => x.ExpiresAt)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.HasOne(x => x.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Discount)
            .WithMany(d => d.Reservations)
            .HasForeignKey(x => x.DiscountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
