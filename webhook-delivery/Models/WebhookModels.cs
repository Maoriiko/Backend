namespace WebhookSystem.Models;

public class WebhookEndpoint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Url { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public string Events { get; set; } = "*"; // comma-separated or "*" for all
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DeliveryLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EndpointId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public int? ResponseCode { get; set; }
    public string? ResponseBody { get; set; }
    public bool Success { get; set; }
    public int Attempts { get; set; }
    public DateTime DeliveredAt { get; set; } = DateTime.UtcNow;
    public string? ErrorMessage { get; set; }
}

public record RegisterEndpointRequest(string Url, string? Events = "*");
public record TriggerEventRequest(string EventType, object Payload);
