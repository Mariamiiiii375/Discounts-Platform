using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Infrastructure.Repositories;

public class MerchantRepository : IMerchantRepository
{
    private readonly DiscountsDbContext _context;

    public MerchantRepository(DiscountsDbContext context)
    {
        _context = context;
    }

    public async Task<Merchant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Merchants
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<Merchant?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Merchants
            .FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<Merchant>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Merchants
            .Include(m => m.User)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Merchant merchant, CancellationToken cancellationToken = default)
    {
        await _context.Merchants.AddAsync(merchant, cancellationToken);
    }

    public void Update(Merchant merchant)
    {
        _context.Merchants.Update(merchant);
    }

    public void Remove(Merchant merchant)
    {
        _context.Merchants.Remove(merchant);
    }
}
