namespace LoopedAPI.Models;

public class Post
{
    public int Id { get; set; }
    public required int UserId { get; set; }
    public User? User { get; set; }

    public string? Body { get; set; }
    public string? ImageUrl { get; set; }

    public int LikeCount { get; set; } = 0;
    public int CommentCount { get; set; } = 0;
    public int RepostCount { get; set; } = 0;
    public int ShareCount { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}