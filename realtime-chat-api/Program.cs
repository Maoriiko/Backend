using ChatApi.Data;
using ChatApi.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=chat.db"));
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();
app.UseSwagger(); app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.MapHub<ChatHub>("/hubs/chat");

// REST endpoints for room management
app.MapGet("/rooms", (AppDbContext db) => db.Rooms.ToList());
app.MapPost("/rooms", async (ChatApi.Models.Room room, AppDbContext db) =>
{
    room.Id = Guid.NewGuid().ToString("N")[..8];
    db.Rooms.Add(room);
    await db.SaveChangesAsync();
    return Results.Created($"/rooms/{room.Id}", room);
});
app.MapGet("/rooms/{id}/messages", (string id, AppDbContext db, int take = 50) =>
    db.Messages.Where(m => m.RoomId == id).OrderByDescending(m => m.SentAt).Take(take).OrderBy(m => m.SentAt).ToList());

app.Run();
