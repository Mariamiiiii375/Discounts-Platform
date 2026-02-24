using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly DiscountsDbContext _context;

    public ReservationRepository(DiscountsDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.Discount)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Reservation?> GetActiveByUserAndDiscountAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.Discount)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.DiscountId == discountId && r.ExpiresAt > DateTime.UtcNow, cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Where(r => r.UserId == userId)
            .Include(r => r.User)
            .Include(r => r.Discount)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Reservation>> GetExpiredAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Where(r => r.ExpiresAt <= DateTime.UtcNow)
            .Include(r => r.Discount)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        await _context.Reservations.AddAsync(reservation, cancellationToken);
    }

    public void Remove(Reservation reservation)
    {
        _context.Reservations.Remove(reservation);
    }
}
