using Discounts.Domain.Common.Entities;

namespace Discounts.Domain.Common.Contracts;

public interface IMerchantRepository
{
    Task<Merchant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Merchant?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Merchant>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Merchant merchant, CancellationToken cancellationToken = default);
    void Update(Merchant merchant);
    void Remove(Merchant merchant);
}
