using AuditLog.Data;
using AuditLog.Models;
using System.Diagnostics;

namespace AuditLog.Middleware;

public class AuditMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        var sw = Stopwatch.StartNew();
        var originalBody = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await next(context);
        sw.Stop();

        var entry = new AuditEntry
        {
            Method = context.Request.Method,
            Path = context.Request.Path,
            QueryString = context.Request.QueryString.ToString(),
            StatusCode = context.Response.StatusCode,
            DurationMs = sw.ElapsedMilliseconds,
            IpAddress = context.Connection.RemoteIpAddress?.ToString(),
            UserAgent = context.Request.Headers.UserAgent.FirstOrDefault(),
            UserId = context.User?.Identity?.Name
        };
        db.AuditLog.Add(entry);
        await db.SaveChangesAsync();

        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBody);
        context.Response.Body = originalBody;
    }
}
