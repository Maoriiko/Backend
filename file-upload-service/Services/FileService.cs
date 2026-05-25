using FileUploadService.Data;
using FileUploadService.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace FileUploadService.Services;

public class FileService(AppDbContext db, IWebHostEnvironment env, ILogger<FileService> logger)
{
    private static readonly string[] AllowedTypes = ["image/jpeg", "image/png", "image/gif", "text/csv", "application/pdf"];
    private const long MaxSizeBytes = 10 * 1024 * 1024; // 10 MB

    public async Task<UploadedFile> SaveAsync(IFormFile file)
    {
        if (!AllowedTypes.Contains(file.ContentType))
            throw new InvalidOperationException($"File type '{file.ContentType}' not allowed.");
        if (file.Length > MaxSizeBytes)
            throw new InvalidOperationException($"File exceeds max size of {MaxSizeBytes / 1024 / 1024}MB.");

        var uploadDir = Path.Combine(env.ContentRootPath, "uploads");
        Directory.CreateDirectory(uploadDir);

        var ext = Path.GetExtension(file.FileName);
        var storedName = $"{Guid.NewGuid()}{ext}";
        var path = Path.Combine(uploadDir, storedName);

        await using var stream = File.Create(path);
        await file.CopyToAsync(stream);

        var record = new UploadedFile
        {
            OriginalName = file.FileName,
            StoredPath = path,
            ContentType = file.ContentType,
            SizeBytes = file.Length
        };
        db.Files.Add(record);
        await db.SaveChangesAsync();
        return record;
    }

    public async Task ProcessAsync(Guid fileId)
    {
        var file = await db.Files.FindAsync(fileId);
        if (file is null) return;

        file.Status = ProcessingStatus.Processing;
        await db.SaveChangesAsync();

        try
        {
            if (file.ContentType.StartsWith("image/"))
            {
                var processedPath = file.StoredPath.Replace("uploads", "processed");
                Directory.CreateDirectory(Path.GetDirectoryName(processedPath)!);
                using var img = await Image.LoadAsync(file.StoredPath);
                img.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(800, 600) }));
                await img.SaveAsync(processedPath);
                file.ProcessedPath = processedPath;
            }
            file.Status = ProcessingStatus.Completed;
            file.ProcessedAt = DateTime.UtcNow;
            logger.LogInformation("Processed file {Id}", fileId);
        }
        catch (Exception ex)
        {
            file.Status = ProcessingStatus.Failed;
            file.ErrorMessage = ex.Message;
            logger.LogError(ex, "Failed to process file {Id}", fileId);
        }
        await db.SaveChangesAsync();
    }
}
