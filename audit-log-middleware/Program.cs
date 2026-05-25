using AuditLog.Data;
using AuditLog.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=audit.db"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseMiddleware<AuditMiddleware>();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapGet("/products", () => new[] { new { Id = 1, Name = "Product A" }, new { Id = 2, Name = "Product B" } });
app.MapGet("/audit", async (AppDbContext db, int take = 50) =>
    await db.AuditLog.OrderByDescending(a => a.Timestamp).Take(take).ToListAsync());
app.MapGet("/audit/stats", async (AppDbContext db) => new
{
    TotalRequests = await db.AuditLog.CountAsync(),
    AverageDurationMs = await db.AuditLog.AverageAsync(a => (double)a.DurationMs),
    ErrorCount = await db.AuditLog.CountAsync(a => a.StatusCode >= 400),
    TopPaths = await db.AuditLog.GroupBy(a => a.Path).Select(g => new { Path = g.Key, Count = g.Count() }).OrderByDescending(x => x.Count).Take(5).ToListAsync()
});
app.Run();
