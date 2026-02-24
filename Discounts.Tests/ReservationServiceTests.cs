using Discounts.Application.Reservations;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;
using FluentAssertions;
using Moq;
using Xunit;
using TestHelpers = Discounts.Tests.TestHelpers;

namespace Discounts.Tests;

public class ReservationServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IReservationRepository> _reservationRepositoryMock;
    private readonly Mock<IDiscountRepository> _discountRepositoryMock;
    private readonly Mock<IGlobalSettingsRepository> _globalSettingsRepositoryMock;
    private readonly ReservationService _sut;

    public ReservationServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _reservationRepositoryMock = new Mock<IReservationRepository>();
        _discountRepositoryMock = new Mock<IDiscountRepository>();
        _globalSettingsRepositoryMock = new Mock<IGlobalSettingsRepository>();

        _unitOfWorkMock.Setup(u => u.Reservations).Returns(_reservationRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Discounts).Returns(_discountRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.GlobalSettings).Returns(_globalSettingsRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var mapper = TestHelpers.TestMapperFactory.Create();
        _sut = new ReservationService(_unitOfWorkMock.Object, mapper);
    }

    [Fact]
    public async Task GetByUserIdAsync_WhenReservationsExist_ShouldReturnUserReservations()
    {
        var userId = Guid.NewGuid();
        var reservation = TestHelpers.TestDataBuilder.CreateReservation(userId: userId);
        var list = new List<Reservation> { reservation };

        _reservationRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(list);

        var result = await _sut.GetByUserIdAsync(userId);

        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].UserId.Should().Be(userId);
    }

    [Fact]
    public async Task CreateAsync_WithValidApprovedDiscount_ShouldCreateReservationAndReturnId()
    {
        var userId = Guid.NewGuid();
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved, numberOfCoupons: 5);
        var settings = TestHelpers.TestDataBuilder.CreateGlobalSettings(30, 24);

        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);
        _globalSettingsRepositoryMock
            .Setup(x => x.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(settings);

        var result = await _sut.CreateAsync(userId, discountId);

        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
        discount.NumberOfCoupons.Should().Be(4);
        _reservationRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Reservation>(r => r.UserId == userId && r.DiscountId == discountId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenDiscountNotApproved_ShouldReturnNull()
    {
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Pending);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        var result = await _sut.CreateAsync(Guid.NewGuid(), discountId);

        result.Should().BeNull();
        _reservationRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenNoCouponsLeft_ShouldReturnNull()
    {
        var discountId = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, status: DiscountStatus.Approved, numberOfCoupons: 0);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        var result = await _sut.CreateAsync(Guid.NewGuid(), discountId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CancelAsync_WhenReservationBelongsToUser_ShouldCancelAndReturnTrue()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var discountId = Guid.NewGuid();
        var reservation = TestHelpers.TestDataBuilder.CreateReservation(id, userId, discountId);
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(discountId, numberOfCoupons: 3);

        _reservationRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(discountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        var result = await _sut.CancelAsync(id, userId);

        // assert
        result.Should().BeTrue();
        discount.NumberOfCoupons.Should().Be(4);
        _reservationRepositoryMock.Verify(x => x.Remove(reservation), Times.Once);
    }

    [Fact]
    public async Task CancelAsync_WhenReservationBelongsToDifferentUser_ShouldReturnFalse()
    {
        var id = Guid.NewGuid();
        var reservation = TestHelpers.TestDataBuilder.CreateReservation(id, userId: Guid.NewGuid());
        _reservationRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);

        //act
        var result = await _sut.CancelAsync(id, Guid.NewGuid());

        // assert
        result.Should().BeFalse();
        _reservationRepositoryMock.Verify(x => x.Remove(It.IsAny<Reservation>()), Times.Never);
    }
}
