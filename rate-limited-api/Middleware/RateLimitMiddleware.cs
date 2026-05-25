using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Distributed;

namespace RateLimitedApi.Middleware;

public class RateLimitMiddleware(RequestDelegate next, IDistributedCache cache)
{
    private static readonly ConcurrentDictionary<string, (int Count, DateTime Window)> Memory = new();
    private const int MaxRequests = 60;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public async Task InvokeAsync(HttpContext context)
    {
        var apiKey = context.Request.Headers["X-Api-Key"].FirstOrDefault();
        if (string.IsNullOrEmpty(apiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Missing X-Api-Key header." });
            return;
        }

        var (allowed, remaining, resetAt) = CheckRateLimit(apiKey);
        context.Response.Headers["X-RateLimit-Limit"] = MaxRequests.ToString();
        context.Response.Headers["X-RateLimit-Remaining"] = remaining.ToString();
        context.Response.Headers["X-RateLimit-Reset"] = new DateTimeOffset(resetAt).ToUnixTimeSeconds().ToString();

        if (!allowed)
        {
            context.Response.StatusCode = 429;
            context.Response.Headers["Retry-After"] = ((int)(resetAt - DateTime.UtcNow).TotalSeconds).ToString();
            await context.Response.WriteAsJsonAsync(new { error = "Rate limit exceeded.", retryAfter = resetAt });
            return;
        }
        await next(context);
    }

    private static (bool Allowed, int Remaining, DateTime Reset) CheckRateLimit(string key)
    {
        var now = DateTime.UtcNow;
        Memory.AddOrUpdate(key,
            _ => (1, now + Window),
            (_, old) =>
            {
                if (now > old.Window) return (1, now + Window);
                return old.Count < MaxRequests ? (old.Count + 1, old.Window) : old;
            });
        var state = Memory[key];
        var allowed = state.Count <= MaxRequests;
        return (allowed, Math.Max(0, MaxRequests - state.Count), state.Window);
    }
}
