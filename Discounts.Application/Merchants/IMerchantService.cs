using Discounts.Application.Merchants.DTOs;

namespace Discounts.Application.Merchants;

public interface IMerchantService
{
    Task<MerchantDashboardDto?> GetDashboardAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<MerchantSalesHistoryDto?> GetSalesHistoryAsync(Guid merchantId, CancellationToken cancellationToken = default);
}
