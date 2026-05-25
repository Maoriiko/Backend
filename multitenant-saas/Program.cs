using MultiTenantSaas.Data;
using MultiTenantSaas.Middleware;
using MultiTenantSaas.Models;
using MultiTenantSaas.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MasterDbContext>(o => o.UseSqlite("Data Source=master.db"));
builder.Services.AddScoped<TenantContext>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseMiddleware<TenantMiddleware>();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<MasterDbContext>().Database.EnsureCreated();

app.MapHealthChecks("/health");

app.MapPost("/tenants/register", async (RegisterTenantRequest req, MasterDbContext db) =>
{
    if (await db.Tenants.AnyAsync(t => t.Subdomain == req.Subdomain))
        return Results.Conflict("Subdomain already taken.");
    var tenant = new Tenant { Id = Guid.NewGuid().ToString("N")[..12], Name = req.Name, Subdomain = req.Subdomain };
    db.Tenants.Add(tenant);
    await db.SaveChangesAsync();
    return Results.Created($"/tenants/{tenant.Id}", tenant);
});

app.MapGet("/tenants/{id}", async (string id, MasterDbContext db) =>
{
    var t = await db.Tenants.FindAsync(id);
    return t is null ? Results.NotFound() : Results.Ok(t);
});

app.MapGet("/tenant/info", (TenantContext ctx, MasterDbContext db) =>
    ctx.IsResolved ? Results.Ok(db.Tenants.Find(ctx.TenantId)) : Results.BadRequest("No tenant context"));

app.MapGet("/users", async (TenantContext ctx, MasterDbContext db) =>
    await db.Users.Where(u => u.TenantId == ctx.TenantId).Select(u => new { u.Id, u.Email, u.Role }).ToListAsync());

app.Run();

public record RegisterTenantRequest(string Name, string Subdomain, string AdminEmail);
