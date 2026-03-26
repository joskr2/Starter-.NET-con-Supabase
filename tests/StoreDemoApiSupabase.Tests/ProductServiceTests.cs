using Microsoft.Extensions.Logging;
using Moq;
using StoreDemoApiSupabase.Application.DTOs;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Application.Services;
using StoreDemoApiSupabase.Domain.Entities;
using Xunit;

namespace StoreDemoApiSupabase.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly Mock<ILogger<ProductService>> _mockLogger;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _mockLogger = new Mock<ILogger<ProductService>>();
        _sut = new ProductService(_mockLogger.Object, _mockRepo.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProducts_ReturnsProductResponses()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Cerveza", Price = 10m, CreatedAt = DateTime.UtcNow }
        };
        _mockRepo.Setup(r => r.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _sut.GetAllAsync();

        var list = result.ToList();
        Assert.Single(list);
        Assert.Equal("Cerveza", list[0].Name);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsProductResponse()
    {
        var request = new CreateProductRequest("Test", 9.99m, "Description");
        var created = new Product { Id = 1, Name = "Test", Price = 9.99m, CreatedAt = DateTime.UtcNow };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        var result = await _sut.CreateAsync(request);

        Assert.Equal("Test", result.Name);
        Assert.Equal(9.99m, result.Price);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsProductResponse()
    {
        var product = new Product { Id = 1, Name = "Test", Price = 9.99m, CreatedAt = DateTime.UtcNow };
        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingProduct_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _sut.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_ReturnsUpdatedProduct()
    {
        var request = new UpdateProductRequest("Updated", 15.99m, "New description");
        var product = new Product { Id = 1, Name = "Updated", Price = 15.99m, Description = "New description", CreatedAt = DateTime.UtcNow };

        _mockRepo.Setup(r => r.UpdateAsync(1, It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _sut.UpdateAsync(1, request);

        Assert.NotNull(result);
        Assert.Equal("Updated", result.Name);
        Assert.Equal(15.99m, result.Price);
    }

    [Fact]
    public async Task DeleteAsync_ExistingProduct_ReturnsTrue()
    {
        _mockRepo.Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.DeleteAsync(1);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingProduct_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.DeleteAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _sut.DeleteAsync(999);

        Assert.False(result);
    }
}
