using Discounts.Domain.Common.Entities;

namespace Discounts.Domain.Common.Contracts;

public interface IGlobalSettingsRepository
{
    Task<GlobalSettings?> GetAsync(CancellationToken cancellationToken = default);
    Task<GlobalSettings?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(GlobalSettings settings, CancellationToken cancellationToken = default);
    void Update(GlobalSettings settings);
}
