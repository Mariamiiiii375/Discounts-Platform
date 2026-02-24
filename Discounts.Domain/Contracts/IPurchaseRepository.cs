using Discounts.Domain.Common.Entities;

namespace Discounts.Domain.Common.Contracts;

public interface IPurchaseRepository
{
    Task<Purchase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Purchase>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Purchase>> GetByDiscountIdAsync(Guid discountId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUserAndDiscountAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default);
    Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default);
}
