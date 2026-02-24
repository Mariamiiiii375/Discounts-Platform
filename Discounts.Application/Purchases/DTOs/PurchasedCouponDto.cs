using Discounts.Domain.Common.Enums;

namespace Discounts.Application.Purchases.DTOs;

public class PurchasedCouponDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime PurchasedAt { get; set; }
    public string Code { get; set; } = string.Empty;
    public CouponStatus Status { get; set; }
    public string DiscountTitle { get; set; } = string.Empty;
}
