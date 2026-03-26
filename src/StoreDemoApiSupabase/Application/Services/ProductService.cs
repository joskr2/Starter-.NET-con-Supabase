using StoreDemoApiSupabase.Application.DTOs;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Domain.Entities;

namespace StoreDemoApiSupabase.Application.Services;

public class ProductService(ILogger<ProductService> logger, IProductRepository repository) : IProductService
{
    private readonly ILogger<ProductService> _logger = logger;
    private readonly IProductRepository _repository = repository;

    public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Getting all products");
        var products = await _repository.GetAllAsync(ct);
        return products.Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Description, p.CreatedAt));
    }

    public async Task<ProductResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting product {ProductId}", id);
        var product = await _repository.GetByIdAsync(id, ct);
        if (product is null) return null;
        return new ProductResponse(product.Id, product.Name, product.Price, product.Description, product.CreatedAt);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Creating product {ProductName}", request.Name);
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };
        var created = await _repository.CreateAsync(product, ct);
        return new ProductResponse(created.Id, created.Name, created.Price, created.Description, created.CreatedAt);
    }

    public async Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating product {ProductId}", id);
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description
        };
        var updated = await _repository.UpdateAsync(id, product, ct);
        if (updated is null) return null;
        return new ProductResponse(updated.Id, updated.Name, updated.Price, updated.Description, updated.CreatedAt);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        _logger.LogInformation("Deleting product {ProductId}", id);
        return await _repository.DeleteAsync(id, ct);
    }
}
