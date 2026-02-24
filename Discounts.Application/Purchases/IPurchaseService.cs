using Discounts.Application.Purchases.DTOs;

namespace Discounts.Application.Purchases;

public interface IPurchaseService
{
    Task<IReadOnlyList<PurchasedCouponDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PurchasedCouponDto?> PurchaseAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default);
}
