using Discounts.Domain.Common.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Persistence.Context;

public class DiscountsDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public DiscountsDbContext(DbContextOptions<DiscountsDbContext> options) : base(options)
    {
    }

    public DbSet<Discount> Discounts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Merchant> Merchants { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<GlobalSettings> GlobalSettings { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DiscountsDbContext).Assembly);
    }
}