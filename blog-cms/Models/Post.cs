namespace BlogCms.Models;

public enum PostStatus { Draft, Published, Archived }

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Excerpt { get; set; }
    public string? CoverImageUrl { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Draft;
    public string Author { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty; // comma-separated
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; } = 0;
}

public record CreatePostRequest(string Title, string Content, string Author, string Category, string Tags = "", PostStatus Status = PostStatus.Draft);
