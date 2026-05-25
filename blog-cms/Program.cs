using BlogCms.Data;
using BlogCms.Models;
using BlogCms.Services;
using Markdig;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=blog.db"));
builder.Services.AddScoped<SlugService>();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.UseStaticFiles();
app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Posts.Any())
        db.Posts.Add(new Post { Title = "Hello World", Slug = "hello-world", Content = "# Welcome\nThis is your first post.", Author = "Admin", Category = "General", Status = PostStatus.Published, PublishedAt = DateTime.UtcNow });
    db.SaveChanges();
}

// Public API
app.MapGet("/api/posts", async (AppDbContext db, string? category, string? tag, int page = 1, int size = 10) =>
{
    var q = db.Posts.Where(p => p.Status == PostStatus.Published);
    if (!string.IsNullOrEmpty(category)) q = q.Where(p => p.Category == category);
    if (!string.IsNullOrEmpty(tag)) q = q.Where(p => p.Tags.Contains(tag));
    var total = await q.CountAsync();
    var posts = await q.OrderByDescending(p => p.PublishedAt).Skip((page-1)*size).Take(size).ToListAsync();
    return Results.Ok(new { Data = posts, Total = total });
});

app.MapGet("/api/posts/{slug}", async (string slug, AppDbContext db) =>
{
    var post = await db.Posts.FirstOrDefaultAsync(p => p.Slug == slug && p.Status == PostStatus.Published);
    if (post is null) return Results.NotFound();
    post.ViewCount++;
    await db.SaveChangesAsync();
    return Results.Ok(new { post, ContentHtml = Markdown.ToHtml(post.Content) });
});

// Admin API
app.MapPost("/api/admin/posts", async (CreatePostRequest req, AppDbContext db, SlugService slugSvc) =>
{
    var slug = await slugSvc.GenerateAsync(req.Title);
    var post = new Post { Title = req.Title, Slug = slug, Content = req.Content, Author = req.Author, Category = req.Category, Tags = req.Tags, Status = req.Status };
    if (req.Status == PostStatus.Published) post.PublishedAt = DateTime.UtcNow;
    db.Posts.Add(post);
    await db.SaveChangesAsync();
    return Results.Created($"/api/posts/{post.Slug}", post);
});

app.MapPut("/api/admin/posts/{id:int}", async (int id, CreatePostRequest req, AppDbContext db, SlugService slugSvc) =>
{
    var post = await db.Posts.FindAsync(id);
    if (post is null) return Results.NotFound();
    post.Title = req.Title; post.Content = req.Content; post.Category = req.Category;
    post.Tags = req.Tags; post.Author = req.Author; post.UpdatedAt = DateTime.UtcNow;
    if (req.Status == PostStatus.Published && post.Status != PostStatus.Published)
        post.PublishedAt = DateTime.UtcNow;
    post.Status = req.Status;
    await db.SaveChangesAsync();
    return Results.Ok(post);
});

app.MapDelete("/api/admin/posts/{id:int}", async (int id, AppDbContext db) =>
{
    var post = await db.Posts.FindAsync(id);
    if (post is null) return Results.NotFound();
    post.Status = PostStatus.Archived;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
