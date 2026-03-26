namespace StoreDemoApiSupabase.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public static Product Create(string name, decimal price, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));

        return new Product
        {
            Name = name.Trim(),
            Price = Math.Round(price, 2),
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
}
