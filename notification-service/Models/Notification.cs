namespace NotificationService.Models;

public enum NotificationChannel { Email, Webhook, InApp }
public enum DeliveryStatus { Pending, Sent, Failed }

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public NotificationChannel Channel { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string RenderedSubject { get; set; } = string.Empty;
    public string RenderedBody { get; set; } = string.Empty;
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;
    public int Attempts { get; set; } = 0;
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
}

public record SendNotificationRequest(string Channel, string To, string Template, Dictionary<string, string>? Data = null);
