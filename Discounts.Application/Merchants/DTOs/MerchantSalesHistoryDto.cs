using Discounts.Application.Purchases.DTOs;

namespace Discounts.Application.Merchants.DTOs;

public class MerchantSalesHistoryDto
{
    public IReadOnlyList<PurchasedCouponDto> Purchases { get; set; } = new List<PurchasedCouponDto>();
}
