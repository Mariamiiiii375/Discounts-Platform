using System.ComponentModel.DataAnnotations;

namespace Discounts.Application.GlobalSettings.DTOs;

public class GlobalSettingsDto
{
    public Guid Id { get; set; }

    [Range(5, 120, ErrorMessage = "Reservation duration must be between 5 and 120 minutes.")]
    public int ReservationDurationMinutes { get; set; }

    [Range(1, 168, ErrorMessage = "Merchant edit limit must be between 1 and 168 hours.")]
    public int MerchantEditLimitHours { get; set; }
}
