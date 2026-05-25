using Microsoft.EntityFrameworkCore;
using NotificationService.Data;
using NotificationService.Models;
using NotificationService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=notifications.db"));
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddSingleton<TemplateEngine>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapPost("/notifications", async (SendNotificationRequest req, AppDbContext db, TemplateEngine tmpl, IEmailSender email) =>
{
    if (!Enum.TryParse<NotificationChannel>(req.Channel, true, out var channel))
        return Results.BadRequest("Invalid channel. Use: Email, Webhook, InApp");

    var (subject, body) = tmpl.Render(req.Template, req.Data);
    var notification = new Notification
    {
        Channel = channel, Recipient = req.To,
        TemplateName = req.Template, RenderedSubject = subject, RenderedBody = body
    };
    db.Notifications.Add(notification);
    await db.SaveChangesAsync();

    _ = Task.Run(async () =>
    {
        try
        {
            if (channel == NotificationChannel.Email) await email.SendAsync(req.To, subject, body);
            notification.Status = DeliveryStatus.Sent;
            notification.SentAt = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            notification.Status = DeliveryStatus.Failed;
            notification.ErrorMessage = ex.Message;
        }
        notification.Attempts++;
        await db.SaveChangesAsync();
    });

    return Results.Accepted($"/notifications/{notification.Id}", new { notification.Id, notification.Status });
});

app.MapGet("/notifications/{id:guid}", async (Guid id, AppDbContext db) =>
{
    var n = await db.Notifications.FindAsync(id);
    return n is null ? Results.NotFound() : Results.Ok(n);
});

app.MapGet("/notifications", async (AppDbContext db, DeliveryStatus? status, int page = 1, int size = 20) =>
    await db.Notifications
        .Where(n => !status.HasValue || n.Status == status)
        .OrderByDescending(n => n.CreatedAt)
        .Skip((page - 1) * size).Take(size).ToListAsync());

app.Run();
