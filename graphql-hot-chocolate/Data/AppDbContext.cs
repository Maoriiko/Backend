using Microsoft.EntityFrameworkCore; using GraphqlApi.Models;
namespace GraphqlApi.Data;
public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
{ public DbSet<Book> Books => Set<Book>(); public DbSet<Review> Reviews => Set<Review>(); }
