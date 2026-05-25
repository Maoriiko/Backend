using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Retry;

namespace BackgroundHostedService.Services;

public class DataSyncService(IServiceProvider services, ILogger<DataSyncService> logger) : BackgroundService
{
    private readonly ResiliencePipeline _retryPipeline = new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions { MaxRetryAttempts = 3, Delay = TimeSpan.FromSeconds(5) })
        .Build();

    private DateTime _lastRun = DateTime.MinValue;
    private string _lastStatus = "Never run";
    private int _syncCount = 0;

    public string GetStatus() => $"Last run: {_lastRun:HH:mm:ss}, Status: {_lastStatus}, Syncs: {_syncCount}";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("DataSyncService starting...");
        while (!stoppingToken.IsCancellationRequested)
        {
            await _retryPipeline.ExecuteAsync(async ct =>
            {
                logger.LogInformation("Starting sync cycle #{Count}", ++_syncCount);
                await PerformSyncAsync(ct);
                _lastRun = DateTime.UtcNow;
                _lastStatus = "Success";
            }, stoppingToken);

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private async Task PerformSyncAsync(CancellationToken ct)
    {
        // Simulate fetching from an external API and storing results
        await Task.Delay(2000, ct);
        logger.LogInformation("Sync completed successfully");
    }
}
