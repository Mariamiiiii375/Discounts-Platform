using Discounts.Domain.Common.Entities;

namespace Discounts.Domain.Common.Contracts;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetValidTokenAsync(Guid userId, string token, CancellationToken cancellationToken = default);
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    void Remove(RefreshToken refreshToken);
    Task SaveAsync(CancellationToken cancellationToken = default);
}
