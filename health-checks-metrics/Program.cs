using Microsoft.EntityFrameworkCore;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("Service is running"))
    .AddCheck<DiskSpaceHealthCheck>("disk_space");

var app = builder.Build();
app.UseHttpMetrics();
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
app.MapMetrics("/metrics");
app.MapGet("/", () => "OK");
app.Run();

public class DiskSpaceHealthCheck : Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck
{
    public Task<Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult> CheckHealthAsync(
        Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var drive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady);
        if (drive is null) return Task.FromResult(Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy("No drives found"));
        var freePercent = (double)drive.AvailableFreeSpace / drive.TotalSize * 100;
        return Task.FromResult(freePercent > 10
            ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Disk: {freePercent:F1}% free")
            : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Degraded($"Low disk: {freePercent:F1}% free"));
    }
}
