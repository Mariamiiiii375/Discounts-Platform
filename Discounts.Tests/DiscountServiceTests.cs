using Discounts.Application.Discounts;
using Discounts.Application.Discounts.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;
using FluentAssertions;
using Moq;
using Xunit;
using TestHelpers = Discounts.Tests.TestHelpers;

namespace Discounts.Tests;

public class DiscountServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDiscountRepository> _discountRepositoryMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly Mock<IGlobalSettingsRepository> _globalSettingsRepositoryMock;
    private readonly DiscountService _sut;

    public DiscountServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _discountRepositoryMock = new Mock<IDiscountRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _globalSettingsRepositoryMock = new Mock<IGlobalSettingsRepository>();

        _unitOfWorkMock.Setup(u => u.Discounts).Returns(_discountRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Categories).Returns(_categoryRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.GlobalSettings).Returns(_globalSettingsRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var mapper = TestHelpers.TestMapperFactory.Create();
        _sut = new DiscountService(_unitOfWorkMock.Object, mapper);
    }

    [Fact]
    public async Task GetApprovedAsync_WhenDiscountsExist_ShouldReturnApprovedOnly()
    {
        // Arrange
        var category = TestHelpers.TestDataBuilder.CreateCategory();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(categoryId: category.Id, status: DiscountStatus.Approved);
        discount.Category = category;
        var list = new List<Discount> { discount };
        _discountRepositoryMock
            .Setup(x => x.GetApprovedAsync(null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(list);

        // Act
        var result = await _sut.GetApprovedAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Title.Should().Be("Test Discount");
    }

    [Fact]
    public async Task GetDetailsAsync_WhenDiscountExists_ShouldReturnDetails()
    {
        // Arrange
        var id = Guid.NewGuid();
        var category = TestHelpers.TestDataBuilder.CreateCategory();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(id, categoryId: category.Id);
        discount.Category = category;
        _discountRepositoryMock
            .Setup(x => x.GetByIdWithDetailsAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        // Act
        var result = await _sut.GetDetailsAsync(id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Title.Should().Be("Test Discount");
    }

    [Fact]
    public async Task GetDetailsAsync_WhenDiscountNotExists_ShouldReturnNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _discountRepositoryMock
            .Setup(x => x.GetByIdWithDetailsAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Discount?)null);

        // Act
        var result = await _sut.GetDetailsAsync(id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WithValidCategory_ShouldCreateAndReturnId()
    {
        var categoryId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();
        var category = TestHelpers.TestDataBuilder.CreateCategory(categoryId);
        var settings = TestHelpers.TestDataBuilder.CreateGlobalSettings(30, 24);
        var dto = new CreateDiscountDto
        {
            Title = "New Discount",
            Description = "Desc",
            CategoryId = categoryId,
            OriginalPrice = 50,
            DiscountedPrice = 40,
            NumberOfCoupons = 10,
            ValidUntil = DateTime.UtcNow.AddDays(5)
        };

        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        _globalSettingsRepositoryMock
            .Setup(x => x.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(settings);

        // Act
        var result = await _sut.CreateAsync(dto, merchantId);

        // Assert
        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
        _discountRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Discount>(d =>
                d.Title == "New Discount" &&
                d.MerchantId == merchantId &&
                d.Status == DiscountStatus.Pending),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryNotExists_ShouldReturnNull()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var dto = new CreateDiscountDto { CategoryId = categoryId, Title = "Test", Description = "Desc" };
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        var result = await _sut.CreateAsync(dto, Guid.NewGuid());

        // Assert
        result.Should().BeNull();
        _discountRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Discount>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_WhenDiscountIsPending_ShouldApproveAndReturnTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(id, status: DiscountStatus.Pending);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        // Act
        var result = await _sut.ApproveAsync(id);

        result.Should().BeTrue();
        discount.Status.Should().Be(DiscountStatus.Approved);
        discount.RejectionReason.Should().BeNull();
    }

    [Fact]
    public async Task ApproveAsync_WhenDiscountNotExists_ShouldReturnFalse()
    {
        var id = Guid.NewGuid();
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Discount?)null);

        var result = await _sut.ApproveAsync(id);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task RejectAsync_WhenDiscountIsPending_ShouldRejectAndReturnTrue()
    {
        var id = Guid.NewGuid();
        var discount = TestHelpers.TestDataBuilder.CreateDiscount(id, status: DiscountStatus.Pending);
        _discountRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(discount);

        var result = await _sut.RejectAsync(id, "Invalid offer");

        result.Should().BeTrue();
        discount.Status.Should().Be(DiscountStatus.Rejected);
        discount.RejectionReason.Should().Be("Invalid offer");
    }
}
