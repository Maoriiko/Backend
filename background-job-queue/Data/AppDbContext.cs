using Microsoft.EntityFrameworkCore;
using JobQueue.Models;

namespace JobQueue.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Job> Jobs => Set<Job>();
}
