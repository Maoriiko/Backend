using FileUploadService.Data;
using FileUploadService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=files.db"));
builder.Services.AddScoped<FileService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapPost("/upload", async (IFormFileCollection files, FileService svc) =>
{
    var results = new List<object>();
    foreach (var file in files)
    {
        var record = await svc.SaveAsync(file);
        _ = Task.Run(() => svc.ProcessAsync(record.Id));
        results.Add(new { record.Id, record.OriginalName, record.ContentType, record.SizeBytes, record.Status });
    }
    return Results.Accepted("/files", results);
}).DisableAntiforgery();

app.MapGet("/files/{id:guid}/status", async (Guid id, AppDbContext db) =>
{
    var file = await db.Files.FindAsync(id);
    return file is null ? Results.NotFound() : Results.Ok(new { file.Id, file.OriginalName, file.Status, file.ProcessedAt, file.ErrorMessage });
});

app.MapGet("/files/{id:guid}/download", async (Guid id, AppDbContext db) =>
{
    var file = await db.Files.FindAsync(id);
    if (file is null) return Results.NotFound();
    var path = file.ProcessedPath ?? file.StoredPath;
    if (!File.Exists(path)) return Results.NotFound("File not found on disk.");
    return Results.File(path, file.ContentType, file.OriginalName);
});

app.Run();
