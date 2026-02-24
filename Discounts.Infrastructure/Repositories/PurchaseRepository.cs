using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly DiscountsDbContext _context;

    public PurchaseRepository(DiscountsDbContext context)
    {
        _context = context;
    }

    public async Task<Purchase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Purchases
            .Include(p => p.User)
            .Include(p => p.Discount)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Purchase>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Purchases
            .Where(p => p.UserId == userId)
            .Include(p => p.Discount)
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Purchase>> GetByDiscountIdAsync(Guid discountId, CancellationToken cancellationToken = default)
    {
        return await _context.Purchases
            .Where(p => p.DiscountId == discountId)
            .Include(p => p.User)
            .OrderByDescending(p => p.PurchasedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByUserAndDiscountAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default)
    {
        return await _context.Purchases
            .AnyAsync(p => p.UserId == userId && p.DiscountId == discountId, cancellationToken);
    }

    public async Task AddAsync(Purchase purchase, CancellationToken cancellationToken = default)
    {
        await _context.Purchases.AddAsync(purchase, cancellationToken);
    }
}
