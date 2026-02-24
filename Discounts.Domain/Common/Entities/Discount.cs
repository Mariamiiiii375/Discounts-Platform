using Discounts.Domain.Common.Enums;

namespace Discounts.Domain.Common.Entities;

public class Discount : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal DiscountedPrice { get; set; }
    public int NumberOfCoupons { get; set; }
    public string? Terms { get; set; }
    public DiscountStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public Guid MerchantId { get; set; }
    public DateTime ValidUntil { get; set; }
    public DateTime CanEditUntil { get; set; }

    public Category Category { get; set; } = null!;
    public Merchant Merchant { get; set; } = null!;
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
