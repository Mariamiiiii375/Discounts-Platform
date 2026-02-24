namespace Discounts.Domain.Common.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
}
