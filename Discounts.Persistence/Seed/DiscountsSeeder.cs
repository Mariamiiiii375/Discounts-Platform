using Discounts.Domain.Common.Entities;
using Discounts.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Discounts.Persistence.Seed;

public class DiscountsSeeder
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly UserManager<User> _userManager;
    private readonly DiscountsDbContext _dbContext;
    private readonly ILogger<DiscountsSeeder> _logger;

    public const string AdministratorRole = "Administrator";
    public const string MerchantRole = "Merchant";
    public const string CustomerRole = "Customer";

    public const string AdminEmail = "admin@discounts.ge";
    public const string AdminPassword = "Admin123!";

    public const string MerchantEmail = "merchant@discounts.ge";
    public const string MerchantPassword = "Merchant123!";

    public const string CustomerEmail = "customer@discounts.ge";
    public const string CustomerPassword = "Customer123!";

    public DiscountsSeeder(
        RoleManager<IdentityRole<Guid>> roleManager,
        UserManager<User> userManager,
        DiscountsDbContext dbContext,
        ILogger<DiscountsSeeder> logger)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedGlobalSettingsAsync(cancellationToken);
        await SeedAdminAsync(cancellationToken);
        await SeedMerchantAsync(cancellationToken);
        await SeedCustomerAsync(cancellationToken);
    }

    private async Task SeedGlobalSettingsAsync(CancellationToken cancellationToken)
    {
        var existing = await _dbContext.GlobalSettings.FirstOrDefaultAsync(cancellationToken);
        if (existing != null)
            return;

        var settings = new GlobalSettings
        {
            Id = Guid.NewGuid(),
            ReservationDurationMinutes = 30,
            MerchantEditLimitHours = 24,
            CreatedAt = DateTime.UtcNow
        };
        await _dbContext.GlobalSettings.AddAsync(settings, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created default GlobalSettings.");
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        var roles = new[] { AdministratorRole, MerchantRole, CustomerRole };

        foreach (var roleName in roles)
        {
            if (await _roleManager.RoleExistsAsync(roleName))
                continue;

            var role = new IdentityRole<Guid>(roleName);
            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
                _logger.LogInformation("Created role: {Role}", roleName);
            else
                _logger.LogWarning("Failed to create role {Role}: {Errors}", roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private async Task SeedAdminAsync(CancellationToken cancellationToken)
    {
        var existingAdmin = await _userManager.FindByEmailAsync(AdminEmail);
        if (existingAdmin != null)
        {
            await EnsureAdminRoleAsync(existingAdmin, cancellationToken);
            return;
        }

        var admin = new User
        {
            Id = Guid.NewGuid(),
            UserName = AdminEmail,
            Email = AdminEmail,
            EmailConfirmed = true,
            FirstName = "Admin",
            LastName = "User",
            IsBlocked = false,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(admin, AdminPassword);
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed to create admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
            return;
        }

        await _userManager.AddToRoleAsync(admin, AdministratorRole);
        _logger.LogInformation("Created admin user: {Email}", AdminEmail);
    }

    private async Task EnsureAdminRoleAsync(User admin, CancellationToken cancellationToken)
    {
        if (await _userManager.IsInRoleAsync(admin, AdministratorRole))
            return;

        await _userManager.AddToRoleAsync(admin, AdministratorRole);
        _logger.LogInformation("Added Administrator role to existing admin user: {Email}", AdminEmail);
    }

    private async Task SeedMerchantAsync(CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(MerchantEmail);
        if (existingUser != null)
        {
            await EnsureMerchantRoleAndProfileAsync(existingUser, cancellationToken);
            return;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = MerchantEmail,
            Email = MerchantEmail,
            EmailConfirmed = true,
            FirstName = "Test",
            LastName = "Merchant",
            IsBlocked = false,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, MerchantPassword);
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed to create merchant user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
            return;
        }

        await _userManager.AddToRoleAsync(user, MerchantRole);

        var merchant = new Merchant
        {
            Id = Guid.NewGuid(),
            CompanyName = "Test Shop",
            Description = "A test merchant for API testing",
            UserId = user.Id,
            IsBlocked = false,
            CreatedAt = DateTime.UtcNow
        };
        await _dbContext.Merchants.AddAsync(merchant, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created merchant user: {Email}", MerchantEmail);
    }

    private async Task EnsureMerchantRoleAndProfileAsync(User user, CancellationToken cancellationToken)
    {
        if (!await _userManager.IsInRoleAsync(user, MerchantRole))
            await _userManager.AddToRoleAsync(user, MerchantRole);

        var merchant = await _dbContext.Merchants.FirstOrDefaultAsync(m => m.UserId == user.Id, cancellationToken);
        if (merchant == null)
        {
            merchant = new Merchant
            {
                Id = Guid.NewGuid(),
                CompanyName = "Test Shop",
                Description = "A test merchant for API testing",
                UserId = user.Id,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow
            };
            await _dbContext.Merchants.AddAsync(merchant, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Created Merchant profile for existing user: {Email}", MerchantEmail);
        }
    }

    private async Task SeedCustomerAsync(CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(CustomerEmail);
        if (existingUser != null)
        {
            if (!await _userManager.IsInRoleAsync(existingUser, CustomerRole))
                await _userManager.AddToRoleAsync(existingUser, CustomerRole);
            return;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = CustomerEmail,
            Email = CustomerEmail,
            EmailConfirmed = true,
            FirstName = "Test",
            LastName = "Customer",
            IsBlocked = false,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, CustomerPassword);
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed to create customer user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
            return;
        }

        await _userManager.AddToRoleAsync(user, CustomerRole);
        _logger.LogInformation("Created customer user: {Email}", CustomerEmail);
    }
}
