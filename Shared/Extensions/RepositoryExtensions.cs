using Discounts.Domain.Common.Contracts;
using Discounts.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IMerchantRepository, MerchantRepository>();

        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        
        services.AddScoped<IGlobalSettingsRepository, GlobalSettingsRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
