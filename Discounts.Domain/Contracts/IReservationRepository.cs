using Discounts.Domain.Common.Entities;

namespace Discounts.Domain.Common.Contracts;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Reservation?> GetActiveByUserAndDiscountAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Reservation>> GetExpiredAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    void Remove(Reservation reservation);
}
