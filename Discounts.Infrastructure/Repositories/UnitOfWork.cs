using Discounts.Domain.Common.Contracts;
using Discounts.Persistence.Context;

namespace Discounts.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DiscountsDbContext _context;
    private readonly IDiscountRepository _discounts;
    private readonly ICategoryRepository _categories;
    private readonly IMerchantRepository _merchants;
    private readonly IReservationRepository _reservations;
    private readonly IPurchaseRepository _purchases;
    private readonly IGlobalSettingsRepository _globalSettings;

    public UnitOfWork(
        DiscountsDbContext context,
        IDiscountRepository discounts,
        ICategoryRepository categories,
        IMerchantRepository merchants,
        IReservationRepository reservations,
        IPurchaseRepository purchases,
        IGlobalSettingsRepository globalSettings)
    {
        _context = context;
        _discounts = discounts;
        _categories = categories;
        _merchants = merchants;
        _reservations = reservations;
        _purchases = purchases;
        _globalSettings = globalSettings;
    }

    public IDiscountRepository Discounts => _discounts;
    public ICategoryRepository Categories => _categories;
    public IMerchantRepository Merchants => _merchants;
    public IReservationRepository Reservations => _reservations;
    public IPurchaseRepository Purchases => _purchases;
    public IGlobalSettingsRepository GlobalSettings => _globalSettings;

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
