using BackgroundHostedService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<DataSyncService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<DataSyncService>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.MapGet("/status", (DataSyncService svc) => Results.Ok(new { status = svc.GetStatus(), timestamp = DateTime.UtcNow }));
app.Run();
