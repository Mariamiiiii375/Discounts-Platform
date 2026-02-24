using Discounts.Application.GlobalSettings.DTOs;
using FluentValidation;

namespace Discounts.Application.GlobalSettings.Validators;

public class GlobalSettingsDtoValidator : AbstractValidator<GlobalSettingsDto>
{
    public GlobalSettingsDtoValidator()
    {
        RuleFor(x => x.ReservationDurationMinutes)
            .InclusiveBetween(5, 120).WithMessage("Reservation duration must be between 5 and 120 minutes.");

        RuleFor(x => x.MerchantEditLimitHours)
            .InclusiveBetween(1, 168).WithMessage("Merchant edit limit must be between 1 and 168 hours (1 week).");
    }
}
