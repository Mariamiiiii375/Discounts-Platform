using Discounts.Application.Reservations.DTOs;

namespace Discounts.Application.Reservations;

public interface IReservationService
{
    Task<IReadOnlyList<ReservationDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Guid?> CreateAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
}
