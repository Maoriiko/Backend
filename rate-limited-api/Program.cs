using RateLimitedApi.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDistributedMemoryCache();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseMiddleware<RateLimitMiddleware>();

var quotes = new[]
{
    "The only way to do great work is to love what you do. - Steve Jobs",
    "Innovation distinguishes between a leader and a follower. - Steve Jobs",
    "Life is what happens when you're busy making other plans. - John Lennon",
    "The future belongs to those who believe in the beauty of their dreams. - Eleanor Roosevelt",
    "It is during our darkest moments that we must focus to see the light. - Aristotle"
};

var apiKeys = new HashSet<string> { "test-key-123", "demo-key-456" };

app.MapGet("/quotes", (HttpContext ctx) =>
{
    var random = new Random();
    return Results.Ok(new { quote = quotes[random.Next(quotes.Length)], timestamp = DateTime.UtcNow });
}).WithSummary("Get a random quote (rate limited)");

app.MapPost("/keys", () =>
{
    var key = Guid.NewGuid().ToString("N");
    apiKeys.Add(key);
    return Results.Created("/keys", new { key, rateLimit = "60 requests/minute" });
}).WithSummary("Create a new API key");

app.Run();
