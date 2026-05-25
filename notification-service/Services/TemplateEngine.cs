namespace NotificationService.Services;

public class TemplateEngine
{
    private static readonly Dictionary<string, (string Subject, string Body)> Templates = new()
    {
        ["welcome"] = ("Welcome to {{AppName}}!", "<h1>Welcome, {{UserName}}!</h1><p>Your account is ready.</p>"),
        ["reset_password"] = ("Reset your password", "<p>Hi {{UserName}},</p><p>Click <a href='{{ResetLink}}'>here</a> to reset.</p>"),
        ["order_confirmed"] = ("Order #{{OrderId}} confirmed", "<p>Your order for {{ProductName}} is confirmed. Total: {{Total}}</p>")
    };

    public (string Subject, string Body) Render(string templateName, Dictionary<string, string>? data)
    {
        if (!Templates.TryGetValue(templateName, out var template))
            throw new KeyNotFoundException($"Template '{templateName}' not found.");
        var subject = Substitute(template.Subject, data);
        var body = Substitute(template.Body, data);
        return (subject, body);
    }

    private static string Substitute(string text, Dictionary<string, string>? data)
    {
        if (data is null) return text;
        foreach (var (key, value) in data)
            text = text.Replace($"{{{{{key}}}}}", value);
        return text;
    }
}
