using Discounts.Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Discounts.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);
        builder.Property(x => x.UserName)
            .IsRequired()
            .HasMaxLength(256);
        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(x => x.LastName)
            .HasMaxLength(100);
        builder.Property(x => x.IsBlocked)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnType("datetime2");
        builder.Property(x => x.UpdatedAt)
            .HasColumnType("datetime2");

        builder.HasIndex(x => x.Email)
            .IsUnique();
        builder.HasIndex(x => x.UserName)
            .IsUnique();
    }
}
