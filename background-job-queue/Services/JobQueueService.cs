using System.Text.Json;
using System.Threading.Channels;
using JobQueue.Data;
using JobQueue.Models;

namespace JobQueue.Services;

public class JobQueueService
{
    private readonly Channel<Guid> _channel = Channel.CreateBounded<Guid>(new BoundedChannelOptions(100)
    {
        FullMode = BoundedChannelFullMode.Wait
    });

    public ChannelReader<Guid> Reader => _channel.Reader;

    public async Task EnqueueAsync(Guid jobId)
        => await _channel.Writer.WriteAsync(jobId);
}

public class JobProcessor(IServiceProvider services, JobQueueService queue, ILogger<JobProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var jobId in queue.Reader.ReadAllAsync(stoppingToken))
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var job = await db.Jobs.FindAsync(jobId);
            if (job is null) continue;

            job.Status = JobStatus.Running;
            job.StartedAt = DateTime.UtcNow;
            job.Attempts++;
            await db.SaveChangesAsync();

            try
            {
                await ProcessJobAsync(job);
                job.Status = JobStatus.Completed;
                job.CompletedAt = DateTime.UtcNow;
                logger.LogInformation("Job {Id} ({Type}) completed", job.Id, job.Type);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Job {Id} failed (attempt {Attempt})", job.Id, job.Attempts);
                if (job.Attempts < 3)
                {
                    job.Status = JobStatus.Pending;
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, job.Attempts));
                    _ = Task.Delay(delay, stoppingToken).ContinueWith(_ => queue.EnqueueAsync(job.Id));
                }
                else
                {
                    job.Status = JobStatus.Failed;
                    job.ErrorMessage = ex.Message;
                    job.CompletedAt = DateTime.UtcNow;
                }
            }
            await db.SaveChangesAsync();
        }
    }

    private static async Task ProcessJobAsync(Job job)
    {
        await Task.Delay(500); // Simulate work
        switch (job.Type)
        {
            case "SendEmail":
                var email = JsonSerializer.Deserialize<Dictionary<string, string>>(job.Payload);
                Console.WriteLine($"[EMAIL] Sending to {email?["to"]}: {email?["subject"]}");
                break;
            case "ResizeImage":
                Console.WriteLine($"[IMAGE] Resizing image from payload");
                break;
            case "GenerateReport":
                Console.WriteLine($"[REPORT] Generating report");
                break;
            default:
                throw new NotSupportedException($"Unknown job type: {job.Type}");
        }
    }
}
