using Microsoft.EntityFrameworkCore;
using AuditLog.Models;

namespace AuditLog.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AuditEntry> AuditLog => Set<AuditEntry>();
}
