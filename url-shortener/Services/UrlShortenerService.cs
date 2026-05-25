using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;

namespace UrlShortener.Services;

public class UrlShortenerService(AppDbContext db)
{
    private static readonly string Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public async Task<ShortUrl> CreateAsync(ShortenRequest req)
    {
        var slug = req.CustomSlug ?? GenerateSlug(6);
        if (await db.ShortUrls.AnyAsync(s => s.Slug == slug))
            throw new InvalidOperationException("Slug already taken.");
        var shortUrl = new ShortUrl
        {
            Slug = slug,
            OriginalUrl = req.Url,
            ExpiresAt = req.ExpiryDays.HasValue ? DateTime.UtcNow.AddDays(req.ExpiryDays.Value) : null
        };
        db.ShortUrls.Add(shortUrl);
        await db.SaveChangesAsync();
        return shortUrl;
    }

    public async Task<ShortUrl?> ResolveAsync(string slug)
        => await db.ShortUrls.FirstOrDefaultAsync(s => s.Slug == slug && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow));

    public async Task RecordClickAsync(int shortUrlId, string? ip, string? referrer, string? ua)
    {
        db.ClickEvents.Add(new ClickEvent { ShortUrlId = shortUrlId, IpAddress = ip, Referrer = referrer, UserAgent = ua });
        await db.SaveChangesAsync();
    }

    public async Task<object> GetStatsAsync(string slug)
    {
        var url = await db.ShortUrls.Include(s => s.Clicks).FirstOrDefaultAsync(s => s.Slug == slug);
        if (url is null) return null!;
        return new
        {
            url.Slug,
            url.OriginalUrl,
            TotalClicks = url.Clicks.Count,
            UniqueIps = url.Clicks.Select(c => c.IpAddress).Distinct().Count(),
            TopReferrers = url.Clicks.GroupBy(c => c.Referrer ?? "direct")
                .OrderByDescending(g => g.Count()).Take(5)
                .Select(g => new { Referrer = g.Key, Count = g.Count() })
        };
    }

    private static string GenerateSlug(int length)
    {
        var rng = new Random();
        return new string(Enumerable.Range(0, length).Select(_ => Chars[rng.Next(Chars.Length)]).ToArray());
    }
}
