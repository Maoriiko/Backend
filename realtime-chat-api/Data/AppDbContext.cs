using Microsoft.EntityFrameworkCore;
using ChatApi.Models;

namespace ChatApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Room> Rooms => Set<Room>();
}
