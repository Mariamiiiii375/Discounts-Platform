using System.ComponentModel.DataAnnotations;

namespace Discounts.Application.Categories.DTOs;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
