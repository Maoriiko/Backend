using System.Text.RegularExpressions;
using BlogCms.Data;

namespace BlogCms.Services;

public class SlugService(AppDbContext db)
{
    public async Task<string> GenerateAsync(string title)
    {
        var baseSlug = Regex.Replace(title.ToLower(), @"[^a-z0-9\s-]", "").Trim();
        baseSlug = Regex.Replace(baseSlug, @"\s+", "-");
        baseSlug = Regex.Replace(baseSlug, @"-+", "-");

        var slug = baseSlug;
        var count = 2;
        while (db.Posts.Any(p => p.Slug == slug))
            slug = $"{baseSlug}-{count++}";
        return slug;
    }
}
