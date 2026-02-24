using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Infrastructure.Repositories;

public class GlobalSettingsRepository : IGlobalSettingsRepository
{
    private readonly DiscountsDbContext _context;

    public GlobalSettingsRepository(DiscountsDbContext context)
    {
        _context = context;
    }

    public async Task<GlobalSettings?> GetAsync(CancellationToken cancellationToken = default)
    {
        return await _context.GlobalSettings.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GlobalSettings?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.GlobalSettings.FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(GlobalSettings settings, CancellationToken cancellationToken = default)
    {
        await _context.GlobalSettings.AddAsync(settings, cancellationToken);
    }

    public void Update(GlobalSettings settings)
    {
        _context.GlobalSettings.Update(settings);
    }
}
