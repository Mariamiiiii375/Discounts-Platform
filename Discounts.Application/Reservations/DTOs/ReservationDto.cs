namespace Discounts.Application.Reservations.DTOs;

public class ReservationDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid DiscountId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DiscountTitle { get; set; } = string.Empty;
    public DateTime ReservedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}
