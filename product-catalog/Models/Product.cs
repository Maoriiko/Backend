namespace ProductCatalog.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Tags { get; set; } = string.Empty; // comma-separated
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

public record CreateProductRequest(string Name, string Description, string Category, decimal Price, int Stock, string Tags = "");
public record ProductQuery(string? Search, string? Category, decimal? MinPrice, decimal? MaxPrice, bool? InStock, int Page = 1, int PageSize = 20);
