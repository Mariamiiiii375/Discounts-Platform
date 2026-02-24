using AutoMapper;
using Discounts.Application.Merchants.DTOs;
using Discounts.Application.Purchases.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;

namespace Discounts.Application.Merchants;

public class MerchantService : IMerchantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MerchantService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<MerchantDashboardDto?> GetDashboardAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId, cancellationToken);
        if (merchant == null)
            return null;

        var discounts = await _unitOfWork.Discounts.GetByMerchantIdAsync(merchant.Id, cancellationToken);
        var now = DateTime.UtcNow;

        return new MerchantDashboardDto
        {
            ActiveDiscountsCount = discounts.Count(d => d.Status == DiscountStatus.Approved && d.ValidUntil > now),
            ExpiredDiscountsCount = discounts.Count(d => d.ValidUntil <= now),
            PendingDiscountsCount = discounts.Count(d => d.Status == DiscountStatus.Pending)
        };
    }

    public async Task<MerchantSalesHistoryDto?> GetSalesHistoryAsync(Guid merchantId, CancellationToken cancellationToken = default)
    {
        var merchant = await _unitOfWork.Merchants.GetByIdAsync(merchantId, cancellationToken);
        if (merchant == null)
            return null;

        var discounts = await _unitOfWork.Discounts.GetByMerchantIdAsync(merchantId, cancellationToken);
        var allPurchases = new List<Domain.Common.Entities.Purchase>();

        foreach (var discount in discounts)
        {
            var purchases = await _unitOfWork.Purchases.GetByDiscountIdAsync(discount.Id, cancellationToken);
            allPurchases.AddRange(purchases);
        }

        var dtos = _mapper.Map<List<PurchasedCouponDto>>(allPurchases.OrderByDescending(p => p.PurchasedAt));

        return new MerchantSalesHistoryDto { Purchases = dtos };
    }
}
