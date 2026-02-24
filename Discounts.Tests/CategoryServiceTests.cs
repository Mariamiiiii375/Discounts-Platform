using Discounts.Application.Categories;
using Discounts.Application.Categories.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using FluentAssertions;
using Moq;
using Xunit;
using TestHelpers = Discounts.Tests.TestHelpers;

namespace Discounts.Tests;

public class CategoryServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly CategoryService _sut;

    public CategoryServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();

        _unitOfWorkMock.Setup(u => u.Categories).Returns(_categoryRepositoryMock.Object);

        var mapper = TestHelpers.TestMapperFactory.Create();
        _sut = new CategoryService(_unitOfWorkMock.Object, mapper);
    }

    [Fact]
    public async Task GetAllAsync_WhenCategoriesExist_ShouldReturnAllCategories()
    {
        // Arrang

        var categories = new List<Category>
        {
            TestHelpers.TestDataBuilder.CreateCategory(Guid.NewGuid(), "Food"),
            TestHelpers.TestDataBuilder.CreateCategory(Guid.NewGuid(), "Electronics")
        };
        _categoryRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(categories);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Food");
        result[1].Name.Should().Be("Electronics");
    }

    [Fact]
    public async Task GetAllAsync_WhenNoCategories_ShouldReturnEmptyList()
    {
        // Arrange
        _categoryRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Category>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_WhenCategoryExists_ShouldReturnCategory()
    {
        // Arrange
        var id = Guid.NewGuid();
        var category = TestHelpers.TestDataBuilder.CreateCategory(id, "Books");
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Name.Should().Be("Books");
    }

    [Fact]
    public async Task GetByIdAsync_WhenCategoryNotExists_ShouldReturnNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateCategoryAndReturnId()
    {
        // Arrang

        var dto = new CreateCategoryDto { Name = "New Category", Description = "Desc" };
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.CreateAsync(dto);

        // Assert
        result.Should().NotBeEmpty();
        _categoryRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Category>(c => c.Name == "New Category" && c.Description == "Desc"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenCategoryExists_ShouldUpdateAndReturnTrue()
    {
        //Arrange
        var id = Guid.NewGuid();
        var category = TestHelpers.TestDataBuilder.CreateCategory(id, "Old Name");
        var dto = new UpdateCategoryDto { Name = "Updated Name", Description = "New desc" };
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert

        result.Should().BeTrue();
        category.Name.Should().Be("Updated Name");
        category.Description.Should().Be("New desc");
        _categoryRepositoryMock.Verify(x => x.Update(category), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenCategoryNotExists_ShouldReturnFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new UpdateCategoryDto { Name = "Updated", Description = "Desc" };
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.Should().BeFalse();
        _categoryRepositoryMock.Verify(x => x.Update(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_WhenCategoryExists_ShouldRemoveAndReturnTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        var category = TestHelpers.TestDataBuilder.CreateCategory(id);
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.RemoveAsync(id);

        // Assert
        result.Should().BeTrue();
        _categoryRepositoryMock.Verify(x => x.Remove(category), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_WhenCategoryNotExists_ShouldReturnFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await _sut.RemoveAsync(id);

        // Assert
        result.Should().BeFalse();
        _categoryRepositoryMock.Verify(x => x.Remove(It.IsAny<Category>()), Times.Never);
    }
}
