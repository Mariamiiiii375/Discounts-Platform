using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Discounts.Persistence.Context;

public class DiscountsDbContextFactory : IDesignTimeDbContextFactory<DiscountsDbContext>
{
    public DiscountsDbContext CreateDbContext(string[] args)
    {
        
        var connectionString = "Server=localhost,1433;Database=DiscountsDb;User Id=sa;Password=StrongPass!123;TrustServerCertificate=True;";
       
    
        var optionsBuilder = new DbContextOptionsBuilder<DiscountsDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new DiscountsDbContext(optionsBuilder.Options);
    }
}