using Microsoft.Data.Sqlite;
using ProductCatalog.Data;
using ProductCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductCatalog.Services;

public class ProductSearchService(AppDbContext db)
{
    public async Task<(List<Product> Items, int Total)> SearchAsync(ProductQuery q)
    {
        var query = db.Products.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.ToLower();
            query = query.Where(p =>
                EF.Functions.Like(p.Name.ToLower(), $"%{term}%") ||
                EF.Functions.Like(p.Description.ToLower(), $"%{term}%") ||
                EF.Functions.Like(p.Tags.ToLower(), $"%{term}%"));
        }
        if (!string.IsNullOrWhiteSpace(q.Category))
            query = query.Where(p => p.Category == q.Category);
        if (q.MinPrice.HasValue) query = query.Where(p => p.Price >= q.MinPrice.Value);
        if (q.MaxPrice.HasValue) query = query.Where(p => p.Price <= q.MaxPrice.Value);
        if (q.InStock == true) query = query.Where(p => p.Stock > 0);

        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Name)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();
        return (items, total);
    }

    public async Task<List<string>> GetCategoriesAsync()
        => await db.Products.Where(p => p.IsActive).Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();
}
