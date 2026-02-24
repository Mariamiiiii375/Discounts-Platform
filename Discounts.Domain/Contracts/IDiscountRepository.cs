using Discounts.Domain.Common.Entities;

namespace Discounts.Domain.Common.Contracts;

public interface IDiscountRepository
{
    Task<Discount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Discount?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Discount>> GetPendingAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Discount>> GetApprovedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Discount>> GetApprovedAsync(Guid? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Discount>> GetByMerchantIdAsync(Guid merchantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Discount>> GetExpiredAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Discount discount, CancellationToken cancellationToken = default);
    void Update(Discount discount);
    void Remove(Discount discount);
}
