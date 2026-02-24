using Discounts.Domain.Common.Enums;

namespace Discounts.Application.Discounts.DTOs;

public class DiscountListDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal OriginalPrice { get; set; }
    public decimal DiscountedPrice { get; set; }
    public string? ImageUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public DiscountStatus Status { get; set; }
    public DateTime ValidUntil { get; set; }
    public int NumberOfCoupons { get; set; }
}
