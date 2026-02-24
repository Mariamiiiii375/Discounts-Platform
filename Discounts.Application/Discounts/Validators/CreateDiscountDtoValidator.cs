using Discounts.Application.Discounts.DTOs;
using FluentValidation;

namespace Discounts.Application.Discounts.Validators;

public class CreateDiscountDtoValidator : AbstractValidator<CreateDiscountDto>
{
    public CreateDiscountDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category is required.");

        RuleFor(x => x.OriginalPrice)
            .GreaterThan(0).WithMessage("Original price must be greater than 0.");

        RuleFor(x => x.DiscountedPrice)
            .GreaterThan(0).WithMessage("Discounted price must be greater than 0.");

        RuleFor(x => x.DiscountedPrice)
            .LessThanOrEqualTo(x => x.OriginalPrice).WithMessage("Discounted price must not exceed original price.");

        RuleFor(x => x.NumberOfCoupons)
            .GreaterThan(0).WithMessage("Number of coupons must be at least 1.");

        RuleFor(x => x.ValidUntil)
            .GreaterThan(DateTime.UtcNow).WithMessage("Valid until must be in the future.");

        RuleFor(x => x.Terms)
            .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Terms));
    }
}
