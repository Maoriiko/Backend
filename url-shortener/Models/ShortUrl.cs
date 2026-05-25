namespace UrlShortener.Models;

public class ShortUrl
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string OriginalUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    public List<ClickEvent> Clicks { get; set; } = new();
}

public class ClickEvent
{
    public int Id { get; set; }
    public int ShortUrlId { get; set; }
    public string? IpAddress { get; set; }
    public string? Referrer { get; set; }
    public string? UserAgent { get; set; }
    public DateTime ClickedAt { get; set; } = DateTime.UtcNow;
    public ShortUrl ShortUrl { get; set; } = null!;
}

public record ShortenRequest(string Url, string? CustomSlug = null, int? ExpiryDays = null);
