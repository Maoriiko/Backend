namespace JobQueue.Models;

public enum JobStatus { Pending, Running, Completed, Failed }

public class Job
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = string.Empty;
    public string Payload { get; set; } = "{}";
    public JobStatus Status { get; set; } = JobStatus.Pending;
    public int Attempts { get; set; } = 0;
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public record CreateJobRequest(string Type, object Payload);
