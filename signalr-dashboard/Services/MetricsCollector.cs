using Microsoft.AspNetCore.SignalR;
using SignalRDashboard.Hubs;
using System.Diagnostics;

namespace SignalRDashboard.Services;

public class MetricsCollector(IHubContext<MetricsHub> hub, ILogger<MetricsCollector> logger) : BackgroundService
{
    private readonly Queue<MetricSnapshot> _history = new();
    private const int MaxHistory = 60;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var snapshot = CollectMetrics();
            if (_history.Count >= MaxHistory) _history.Dequeue();
            _history.Enqueue(snapshot);

            await hub.Clients.All.SendAsync("MetricsUpdate", snapshot, stoppingToken);

            if (snapshot.CpuPercent > 80)
                await hub.Clients.Group("alerts-80").SendAsync("Alert", new { type = "CPU", value = snapshot.CpuPercent, message = $"CPU usage is {snapshot.CpuPercent:F1}%" }, stoppingToken);

            await Task.Delay(1000, stoppingToken);
        }
    }

    private static MetricSnapshot CollectMetrics()
    {
        var proc = Process.GetCurrentProcess();
        return new MetricSnapshot
        {
            Timestamp = DateTime.UtcNow,
            CpuPercent = Random.Shared.NextDouble() * 100, // Replace with real CPU counter on Windows
            MemoryMb = proc.WorkingSet64 / 1024.0 / 1024.0,
            ThreadCount = proc.Threads.Count,
            HandleCount = proc.HandleCount
        };
    }
}

public record MetricSnapshot
{
    public DateTime Timestamp { get; init; }
    public double CpuPercent { get; init; }
    public double MemoryMb { get; init; }
    public int ThreadCount { get; init; }
    public int HandleCount { get; init; }
}
