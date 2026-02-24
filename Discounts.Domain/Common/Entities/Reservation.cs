namespace Discounts.Domain.Common.Entities;

public class Reservation : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid DiscountId { get; set; }
    public DateTime ReservedAt { get; set; }
    public DateTime ExpiresAt { get; set; }

    public User User { get; set; } = null!;
    public Discount Discount { get; set; } = null!;
}
