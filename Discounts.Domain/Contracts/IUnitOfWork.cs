namespace Discounts.Domain.Common.Contracts;

public interface IUnitOfWork
{
    IDiscountRepository Discounts { get; }
    ICategoryRepository Categories { get; }
    IMerchantRepository Merchants { get; }
    IReservationRepository Reservations { get; }
    IPurchaseRepository Purchases { get; }
    IGlobalSettingsRepository GlobalSettings { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
