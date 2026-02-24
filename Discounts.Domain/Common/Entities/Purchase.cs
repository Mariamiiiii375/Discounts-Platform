using Discounts.Domain.Common.Enums;

namespace Discounts.Domain.Common.Entities;

public class Purchase : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid DiscountId { get; set; }
    public string Code { get; set; } = string.Empty;
    public CouponStatus Status { get; set; }
    public DateTime PurchasedAt { get; set; }

    public User User { get; set; } = null!;
    public Discount Discount { get; set; } = null!;
}
