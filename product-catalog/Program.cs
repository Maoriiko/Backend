using ProductCatalog.Data;
using ProductCatalog.Models;
using ProductCatalog.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=catalog.db"));
builder.Services.AddScoped<ProductSearchService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Laptop Pro 15", Description = "High-performance laptop", Category = "Electronics", Price = 1299.99m, Stock = 15, Tags = "laptop,computer,portable" },
            new Product { Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Category = "Electronics", Price = 49.99m, Stock = 100, Tags = "mouse,wireless,peripheral" },
            new Product { Name = "Standing Desk", Description = "Adjustable height standing desk", Category = "Furniture", Price = 449.00m, Stock = 8, Tags = "desk,office,ergonomic" }
        );
        db.SaveChanges();
    }
}

app.MapGet("/products", async ([AsParameters] ProductQuery query, ProductSearchService svc) =>
{
    var (items, total) = await svc.SearchAsync(query);
    return Results.Ok(new { Data = items, Total = total, query.Page, query.PageSize, Pages = (int)Math.Ceiling((double)total / query.PageSize) });
});

app.MapGet("/products/{id:int}", async (int id, AppDbContext db) =>
{
    var p = await db.Products.FindAsync(id);
    return p is null ? Results.NotFound() : Results.Ok(p);
});

app.MapPost("/products", async (CreateProductRequest req, AppDbContext db) =>
{
    var product = new Product { Name = req.Name, Description = req.Description, Category = req.Category, Price = req.Price, Stock = req.Stock, Tags = req.Tags };
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
});

app.MapPut("/products/{id:int}", async (int id, CreateProductRequest req, AppDbContext db) =>
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return Results.NotFound();
    p.Name = req.Name; p.Description = req.Description; p.Category = req.Category;
    p.Price = req.Price; p.Stock = req.Stock; p.Tags = req.Tags;
    await db.SaveChangesAsync();
    return Results.Ok(p);
});

app.MapDelete("/products/{id:int}", async (int id, AppDbContext db) =>
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return Results.NotFound();
    p.IsActive = false;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapGet("/products/categories", async (ProductSearchService svc) => await svc.GetCategoriesAsync());

app.Run();
