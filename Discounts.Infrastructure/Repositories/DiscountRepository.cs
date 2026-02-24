using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;
using Discounts.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Infrastructure.Repositories;

public class DiscountRepository : IDiscountRepository
{
    private readonly DiscountsDbContext _context;

    public DiscountRepository(DiscountsDbContext context)
    {
        _context = context;
    }

    public async Task<Discount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Discounts.FindAsync([id], cancellationToken);
    }

    public async Task<Discount?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Discounts
            .Include(d => d.Category)
            .Include(d => d.Merchant)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Discount>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Discounts
            .Where(d => d.Status == DiscountStatus.Pending)
            .Include(d => d.Category)
            .Include(d => d.Merchant)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Discount>> GetApprovedAsync(CancellationToken cancellationToken = default)
    {
        return await GetApprovedAsync(null, null, null, cancellationToken);
    }

    public async Task<IReadOnlyList<Discount>> GetApprovedAsync(Guid? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default)
    {
        var query = _context.Discounts
            .Where(d => d.Status == DiscountStatus.Approved && d.ValidUntil > DateTime.UtcNow)
            .Include(d => d.Category)
            .Include(d => d.Merchant)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(d => d.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(d => d.DiscountedPrice >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(d => d.DiscountedPrice <= maxPrice.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Discount>> GetByMerchantIdAsync(Guid merchantId, CancellationToken cancellationToken = default)
    {
        return await _context.Discounts
            .Where(d => d.MerchantId == merchantId)
            .Include(d => d.Category)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Discount>> GetExpiredAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Discounts
            .Where(d => d.ValidUntil <= DateTime.UtcNow && d.Status == DiscountStatus.Approved)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Discount discount, CancellationToken cancellationToken = default)
    {
        await _context.Discounts.AddAsync(discount, cancellationToken);
    }

    public void Update(Discount discount)
    {
        _context.Discounts.Update(discount);
    }

    public void Remove(Discount discount)
    {
        _context.Discounts.Remove(discount);
    }
}
