using Discounts.Application.Categories;
using Discounts.Application.Discounts;
using Discounts.Application.Discounts.Mappings;
using Discounts.Application.Discounts.Validators;
using Discounts.Application.GlobalSettings;
using Discounts.Application.Merchants;
using Discounts.Application.Purchases;
using Discounts.Application.Reservations;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DiscountMappingProfile).Assembly);

        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IMerchantService, MerchantService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<IGlobalSettingsService, GlobalSettingsService>();

        services.AddValidatorsFromAssemblyContaining<CreateDiscountDtoValidator>();

        return services;
    }
}
