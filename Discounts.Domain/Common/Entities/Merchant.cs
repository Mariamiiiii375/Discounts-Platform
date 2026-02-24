namespace Discounts.Domain.Common.Entities;

public class Merchant : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid UserId { get; set; }
    public bool IsBlocked { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Discount> Discounts { get; set; } = new List<Discount>();
}
