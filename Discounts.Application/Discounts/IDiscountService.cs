using Discounts.Application.Discounts.DTOs;

namespace Discounts.Application.Discounts;

public interface IDiscountService
{
    Task<IReadOnlyList<DiscountListDto>> GetApprovedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DiscountListDto>> GetApprovedAsync(Guid? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default);
    Task<DiscountDetailsDto?> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DiscountModerationDto>> GetPendingForModerationAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DiscountListDto>> GetByMerchantIdAsync(Guid merchantId, CancellationToken cancellationToken = default);
    Task<Guid?> CreateAsync(CreateDiscountDto dto, Guid merchantId, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateDiscountDto dto, Guid merchantId, CancellationToken cancellationToken = default);
    Task<bool> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> RejectAsync(Guid id, string rejectionReason, CancellationToken cancellationToken = default);
}
