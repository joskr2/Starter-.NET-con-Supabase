using Supabase.Postgrest;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using StoreDemoApiSupabase.Application.Interfaces;
using StoreDemoApiSupabase.Domain.Entities;

namespace StoreDemoApiSupabase.Infrastructure.Data.Repositories;

[Table("products")]
public class ProductModel : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}

public static class ProductMapper
{
    public static Product ToDomain(this ProductModel m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Price = m.Price,
        Description = m.Description,
        CreatedAt = m.CreatedAt
    };

    public static ProductModel ToModel(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Price = p.Price,
        Description = p.Description,
        CreatedAt = p.CreatedAt
    };
}

public class SupabaseProductRepository(ISupabaseClientFactory clientFactory) : IProductRepository
{
    private Supabase.Client Client => clientFactory.GetClient();

  public async Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var from = (page - 1) * pageSize;
        var response = await Client.From<ProductModel>()
            .Select("id, name, price, description, created_at")
            .Range(from, from + pageSize - 1)
            .Order("created_at", Constants.Ordering.Descending)
            .Get();
        return response.Models.Select(m => m.ToDomain());
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var response = await Client.From<ProductModel>().Where(m => m.Id == id).Single();
        return response?.ToDomain();
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        var model = product.ToModel();
        var response = await Client.From<ProductModel>().Insert(model);
        return response.Models.First().ToDomain();
    }

    public async Task<Product?> UpdateAsync(int id, Product product, CancellationToken ct = default)
    {
        var response = await Client.From<ProductModel>().Where(m => m.Id == id).Single();
        if (response == null) return null;

        response.Name = product.Name;
        response.Price = product.Price;
        response.Description = product.Description;

        var updated = await response.Update<ProductModel>();
        return updated.Models.First().ToDomain();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await Client.From<ProductModel>().Where(m => m.Id == id).Single();
        if (response == null) return false;

        await response.Delete<ProductModel>();
        return true;
    }
}
