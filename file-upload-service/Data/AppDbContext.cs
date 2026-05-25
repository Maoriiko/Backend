using Microsoft.EntityFrameworkCore;
using FileUploadService.Models;

namespace FileUploadService.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UploadedFile> Files => Set<UploadedFile>();
}
