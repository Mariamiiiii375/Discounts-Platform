using Discounts.Domain.Common.Enums;

namespace Discounts.Application.Discounts.DTOs;

public class DiscountModerationDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal OriginalPrice { get; set; }
    public decimal DiscountedPrice { get; set; }
    public string? RejectionReason { get; set; }
    public DiscountStatus Status { get; set; }
}
