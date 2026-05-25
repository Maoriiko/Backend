using Microsoft.EntityFrameworkCore;
using MultiTenantSaas.Models;

namespace MultiTenantSaas.Data;

public class MasterDbContext(DbContextOptions<MasterDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<TenantUser> Users => Set<TenantUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>().HasIndex(t => t.Subdomain).IsUnique();
        modelBuilder.Entity<TenantUser>().HasIndex(u => new { u.TenantId, u.Email }).IsUnique();
    }
}
