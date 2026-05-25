using Microsoft.EntityFrameworkCore;
using WebhookSystem.Models;

namespace WebhookSystem.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<WebhookEndpoint> Endpoints => Set<WebhookEndpoint>();
    public DbSet<DeliveryLog> DeliveryLogs => Set<DeliveryLog>();
}
