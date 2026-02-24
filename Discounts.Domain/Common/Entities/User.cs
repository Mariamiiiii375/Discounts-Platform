using Microsoft.AspNetCore.Identity;

namespace Discounts.Domain.Common.Entities;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Merchant? Merchant { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
