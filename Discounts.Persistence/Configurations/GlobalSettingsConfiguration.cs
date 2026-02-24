using Discounts.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Discounts.Persistence.Configurations;

public class GlobalSettingsConfiguration : IEntityTypeConfiguration<GlobalSettings>
{
    public void Configure(EntityTypeBuilder<GlobalSettings> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReservationDurationMinutes)
            .IsRequired();
        builder.Property(x => x.MerchantEditLimitHours)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2");
        
        builder.Property(x => x.UpdatedAt)
            .HasColumnType("datetime2");
    }
}
