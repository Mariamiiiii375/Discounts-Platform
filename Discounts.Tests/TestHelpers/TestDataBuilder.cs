using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;

namespace Discounts.Tests.TestHelpers;


public static class TestDataBuilder
{
    public static Category CreateCategory(Guid? id = null, string name = "Test Category", string? description = "Test description")
    {
        return new Category
        {
            Id = id ?? Guid.NewGuid(),
            Name = name,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Discount CreateDiscount(
        Guid? id = null,
        Guid? categoryId = null,
        Guid? merchantId = null,
        DiscountStatus status = DiscountStatus.Approved,
        int numberOfCoupons = 5)
    {
        var catId = categoryId ?? Guid.NewGuid();
        var merchId = merchantId ?? Guid.NewGuid();

        return new Discount
        {
            Id = id ?? Guid.NewGuid(),
            Title = "Test Discount",
            Description = "Test description",
            CategoryId = catId,
            MerchantId = merchId,
            OriginalPrice = 100,
            DiscountedPrice = 80,
            NumberOfCoupons = numberOfCoupons,
            Status = status,
            ValidUntil = DateTime.UtcNow.AddDays(7),
            CanEditUntil = DateTime.UtcNow.AddHours(24),
            CreatedAt = DateTime.UtcNow,
            Category = CreateCategory(catId, "Test Category"),
            Merchant = new Merchant { Id = merchId, CompanyName = "Test Merchant", UserId = Guid.NewGuid() }
        };
    }

    public static Reservation CreateReservation(Guid? id = null, Guid? userId = null, Guid? discountId = null)
    {
        var uid = userId ?? Guid.NewGuid();
        var did = discountId ?? Guid.NewGuid();

        return new Reservation
        {
            Id = id ?? Guid.NewGuid(),
            UserId = uid,
            DiscountId = did,
            ReservedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = uid, FirstName = "John", LastName = "Doe" },
            Discount = CreateDiscount(did, status: DiscountStatus.Approved)
        };
    }

    public static GlobalSettings CreateGlobalSettings(int reservationMinutes = 30, int editLimitHours = 24)
    {
        return new GlobalSettings
        {
            Id = Guid.NewGuid(),
            ReservationDurationMinutes = reservationMinutes,
            MerchantEditLimitHours = editLimitHours,
            CreatedAt = DateTime.UtcNow
        };
    }
}
