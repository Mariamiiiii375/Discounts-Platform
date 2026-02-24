namespace Discounts.Domain.Common.Entities;

public class GlobalSettings : BaseEntity
{
    public int ReservationDurationMinutes { get; set; }
    public int MerchantEditLimitHours { get; set; }
}
