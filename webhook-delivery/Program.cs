using WebhookSystem.Data;
using WebhookSystem.Models;
using WebhookSystem.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=webhooks.db"));
builder.Services.AddScoped<WebhookDispatcher>();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapPost("/endpoints", async (RegisterEndpointRequest req, AppDbContext db) =>
{
    var ep = new WebhookEndpoint { Url = req.Url, Events = req.Events ?? "*", Secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)) };
    db.Endpoints.Add(ep);
    await db.SaveChangesAsync();
    return Results.Created($"/endpoints/{ep.Id}", new { ep.Id, ep.Url, ep.Events, Secret = ep.Secret, warning = "Save your secret - it won't be shown again." });
});

app.MapGet("/endpoints", async (AppDbContext db) => await db.Endpoints.Where(e => e.IsActive).ToListAsync());
app.MapDelete("/endpoints/{id:guid}", async (Guid id, AppDbContext db) =>
{
    var ep = await db.Endpoints.FindAsync(id);
    if (ep is null) return Results.NotFound();
    ep.IsActive = false;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapPost("/events", async (TriggerEventRequest req, WebhookDispatcher dispatcher) =>
{
    _ = Task.Run(() => dispatcher.DispatchAsync(req.EventType, req.Payload));
    return Results.Accepted("/deliveries", new { message = "Event queued for delivery", req.EventType });
});

app.MapGet("/deliveries", async (AppDbContext db, string? eventType, int take = 50) =>
    await db.DeliveryLogs
        .Where(d => string.IsNullOrEmpty(eventType) || d.EventType == eventType)
        .OrderByDescending(d => d.DeliveredAt).Take(take).ToListAsync());

app.Run();
