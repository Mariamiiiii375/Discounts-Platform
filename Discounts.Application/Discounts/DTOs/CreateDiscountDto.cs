using System.ComponentModel.DataAnnotations;

namespace Discounts.Application.Discounts.DTOs;

public class CreateDiscountDto
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public Guid CategoryId { get; set; }
    public string? ImageUrl { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Original price must be greater than 0.")]
    public decimal OriginalPrice { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Discounted price must be greater than 0.")]
    public decimal DiscountedPrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Number of coupons must be at least 1.")]
    public int NumberOfCoupons { get; set; }
    public string? Terms { get; set; }
    public DateTime ValidUntil { get; set; }
}
