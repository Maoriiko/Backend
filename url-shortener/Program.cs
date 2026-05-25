using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;
using UrlShortener.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=urls.db"));
builder.Services.AddScoped<UrlShortenerService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapPost("/shorten", async (ShortenRequest req, UrlShortenerService svc, HttpContext ctx) =>
{
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    var result = await svc.CreateAsync(req);
    return Results.Created($"/stats/{result.Slug}", new { shortUrl = $"{baseUrl}/{result.Slug}", result.Slug, result.OriginalUrl, result.ExpiresAt });
});

app.MapGet("/{slug}", async (string slug, UrlShortenerService svc, HttpContext ctx) =>
{
    var url = await svc.ResolveAsync(slug);
    if (url is null) return Results.NotFound("Link not found or expired.");
    var ip = ctx.Connection.RemoteIpAddress?.ToString();
    var referrer = ctx.Request.Headers.Referer.FirstOrDefault();
    var ua = ctx.Request.Headers.UserAgent.FirstOrDefault();
    await svc.RecordClickAsync(url.Id, ip, referrer, ua);
    return Results.Redirect(url.OriginalUrl);
});

app.MapGet("/stats/{slug}", async (string slug, UrlShortenerService svc) =>
{
    var stats = await svc.GetStatsAsync(slug);
    return stats is null ? Results.NotFound() : Results.Ok(stats);
});

app.Run();
