using Discounts.Application.Purchases;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;
using FluentAssertions;
using Moq;
using Xunit;
using TestHelpers = Discounts.Tests.TestHelpers;

namespace Discounts.Tests;

public class PurchaseServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IPurchaseRepository> _purchaseRepositoryMock;
    private readonly Mock<IDiscountRepository> _discountRepositoryMock;
    private readonly Mock<IReservationRepository> _reservationRepositoryMock;
    private readonly PurchaseService _sut;

    public PurchaseServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _purchaseRepositoryMock = new Mock<IPurchaseRepository>();
        _discountRepositoryMock = new Mock<IDiscountRepository>();
        _reservationRepositoryMock = new Mock<IReservationRepository>();

        _unitOfWorkMock.Setup(u => u.Purchases).Returns(_purchaseRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Discounts).Returns(_discountRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Reservations).Returns(_reservationRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        _reservationRepositoryMock
            .Setup(x => x.GetActiveByUserAndDiscountAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation?)null);

        _purchaseRepositoryMock
            .Setup(x => x.ExistsByUserAndDiscountAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var mapper = TestHelpers.TestMapperFactory.Create();
        _sut = new PurchaseService(_unitOfWorkMock.Object, mapper);
    }

    [Fact]
    public async Task GetByUserIdAsync_WhenPurchasesExist_ShouldReturnUserPurchases()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var purchase = CreatePurchaseWithDetails(userId, Guid.NewGuid());
        var list = new List<Purchase> { purchase };
        _purchaseRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(list);

        // Act
        var result = await _sut.GetByUserIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].UserName.Should().NotBeEmpty();
        result[0].DiscountTitle.Should().Be("Test Discount");
    }

    [Fact]
    public async Task PurchaseAsync_WithValidApprovedDiscount_ShouldCreatePurchaseAndReturnCoupon()
    {
        // Arrange

        var userId = Guid.NewGuid();
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved, numberOfCoupons: 5);

        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        Purchase? addedPurchase = null;
        _purchaseRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Purchase>(), It.IsAny<CancellationToken>()))
            .Callback<Purchase, CancellationToken>((p, _) => addedPurchase = p)
            .Returns(Task.CompletedTask);

        _purchaseRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) =>
            {
                if (addedPurchase != null && id == addedPurchase.Id)
                {
                    return new Purchase
                    {
                        Id = addedPurchase.Id,
                        UserId = addedPurchase.UserId,
                        DiscountId = addedPurchase.DiscountId,
                        Code = addedPurchase.Code,
                        Status = addedPurchase.Status,
                        PurchasedAt = addedPurchase.PurchasedAt,
                        User = new User { FirstName = "John", LastName = "Doe" },
                        Discount = new Discount { Title = "Test Discount" }
                    };
                }
                return null;
            });

        // Act
        var result = await _sut.PurchaseAsync(userId, discountId);

        // Asser
        result.Should().NotBeNull();
        result!.Code.Should().NotBeEmpty();
        result.Status.Should().Be(CouponStatus.Active);
        discount.NumberOfCoupons.Should().Be(4);
    }

    [Fact]
    public async Task PurchaseAsync_WhenDiscountNotApproved_ShouldReturnNull()
    {
        // Arrange
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Pending);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        // Act
        var result = await _sut.PurchaseAsync(Guid.NewGuid(), discountId);

        // Assert
        result.Should().BeNull();
        _purchaseRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Purchase>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PurchaseAsync_WhenNoCouponsLeft_ShouldReturnNull()
    {
        // Arrange 
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved, numberOfCoupons: 0);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        // Act
        var result = await _sut.PurchaseAsync(Guid.NewGuid(), discountId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task PurchaseAsync_WhenActiveReservationExists_ShouldConvertReservationToPurchaseAndNotDecrementCoupons()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved, numberOfCoupons: 5);
        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DiscountId = discountId,

            ReservedAt = DateTime.UtcNow.AddMinutes(-10),
            ExpiresAt = DateTime.UtcNow.AddMinutes(20),
            User = new User { FirstName = "John", LastName = "Doe" },
            Discount = discount
        };

        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        _reservationRepositoryMock
            .Setup(x => x.GetActiveByUserAndDiscountAsync(userId, discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);

        Purchase? addedPurchase = null;
        _purchaseRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Purchase>(), It.IsAny<CancellationToken>()))
            .Callback<Purchase, CancellationToken>((p, _) => addedPurchase = p)
            .Returns(Task.CompletedTask);

        _purchaseRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) =>
            {
                if (addedPurchase != null && id == addedPurchase.Id)
                {
                    return new Purchase
                    {
                        Id = addedPurchase.Id,
                        UserId = addedPurchase.UserId,
                        DiscountId = addedPurchase.DiscountId,
                        Code = addedPurchase.Code,
                        Status = addedPurchase.Status,
                        PurchasedAt = addedPurchase.PurchasedAt,
                        User = new User { FirstName = "John", LastName = "Doe" },
                        Discount = new Discount { Title = "Test Discount" }
                    };
                }
                return null;
            });

        // Act
        var result = await _sut.PurchaseAsync(userId, discountId);

        // Assert
        result.Should().NotBeNull();
        result!.Code.Should().NotBeEmpty();
        discount.NumberOfCoupons.Should().Be(5); // Not decremented - was already held by reservation
        _reservationRepositoryMock.Verify(x => x.Remove(reservation), Times.Once);
    }

    [Fact]
    public async Task PurchaseAsync_WhenUserAlreadyPurchasedDiscount_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved, numberOfCoupons: 5);

        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        _purchaseRepositoryMock
            .Setup(x => x.ExistsByUserAndDiscountAsync(userId, discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.PurchaseAsync(userId, discountId);

        // Assert
        result.Should().BeNull();
        _purchaseRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Purchase>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Purchase CreatePurchaseWithDetails(Guid userId, Guid discountId)
    {
        return new Purchase
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DiscountId = discountId,
            Code = "ABC12345",
            Status = CouponStatus.Active,
            
            PurchasedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            User = new User { Id = userId, FirstName = "John", LastName = "Doe" },
            Discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved)
        };
    }
}
