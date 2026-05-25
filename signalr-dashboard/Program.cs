using SignalRDashboard.Hubs;
using SignalRDashboard.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddHostedService<MetricsCollector>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHub<MetricsHub>("/hubs/metrics");
app.MapGet("/api/health", () => Results.Ok(new { status = "up", timestamp = DateTime.UtcNow }));
app.Run();
