using Discounts.Domain.Common.Enums;

namespace Discounts.Application.Discounts.DTOs;

public class DiscountDetailsDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal OriginalPrice { get; set; }
    public decimal DiscountedPrice { get; set; }
    public string? ImageUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public string? Terms { get; set; }
    public int NumberOfCoupons { get; set; }
    public DateTime ValidUntil { get; set; }
    public DateTime CanEditUntil { get; set; }
    public DiscountStatus Status { get; set; }
    public string? RejectionReason { get; set; }
}
