using System.Text.Json;
using JobQueue.Data;
using JobQueue.Models;
using JobQueue.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=jobs.db"), ServiceLifetime.Scoped);
builder.Services.AddSingleton<JobQueueService>();
builder.Services.AddHostedService<JobProcessor>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapPost("/jobs", async (CreateJobRequest req, AppDbContext db, JobQueueService queue) =>
{
    var job = new Job { Type = req.Type, Payload = JsonSerializer.Serialize(req.Payload) };
    db.Jobs.Add(job);
    await db.SaveChangesAsync();
    await queue.EnqueueAsync(job.Id);
    return Results.Accepted($"/jobs/{job.Id}", new { job.Id, job.Status });
});

app.MapGet("/jobs/{id:guid}", async (Guid id, AppDbContext db) =>
{
    var job = await db.Jobs.FindAsync(id);
    return job is null ? Results.NotFound() : Results.Ok(job);
});

app.MapGet("/jobs", async (AppDbContext db, JobStatus? status) =>
    await (status.HasValue ? db.Jobs.Where(j => j.Status == status) : db.Jobs)
        .OrderByDescending(j => j.CreatedAt).Take(20).ToListAsync());

app.Run();
