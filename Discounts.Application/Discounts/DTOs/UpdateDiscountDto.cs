using System.ComponentModel.DataAnnotations;

namespace Discounts.Application.Discounts.DTOs;

public class UpdateDiscountDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string? ImageUrl { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal OriginalPrice { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal DiscountedPrice { get; set; }

    [Range(1, int.MaxValue)]
    public int NumberOfCoupons { get; set; }
    public string? Terms { get; set; }
}
