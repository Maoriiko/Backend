using MultiTenantSaas.Data;
using MultiTenantSaas.Services;
using Microsoft.EntityFrameworkCore;

namespace MultiTenantSaas.Middleware;

public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, TenantContext tenantCtx, MasterDbContext masterDb)
    {
        // Resolve tenant from header, subdomain, or query string
        var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault()
            ?? context.Request.Query["tenant"].FirstOrDefault()
            ?? ExtractSubdomain(context.Request.Host.Host);

        if (!string.IsNullOrEmpty(tenantId))
        {
            var tenant = await masterDb.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId || t.Subdomain == tenantId);
            if (tenant?.IsActive == true)
                tenantCtx.SetTenant(tenant.Id);
        }

        if (!tenantCtx.IsResolved && !IsPublicPath(context.Request.Path))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(new { error = "Tenant not found. Provide X-Tenant-Id header." });
            return;
        }
        await next(context);
    }

    private static string? ExtractSubdomain(string host)
    {
        var parts = host.Split('.');
        return parts.Length >= 3 ? parts[0] : null;
    }

    private static bool IsPublicPath(PathString path)
        => path.StartsWithSegments("/tenants") || path.StartsWithSegments("/swagger") || path.StartsWithSegments("/health");
}
