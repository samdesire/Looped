namespace LoopedAPI.Models;

public class User
{
    public Guid Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; } = String.Empty;
    public required string Email { get; set; }
    public ICollection<string> Roles { get; set; } = new List<string>();
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public string? Major { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public required string Tag { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; } 
    public bool IsDeleted { get; set; } = false;
    public ICollection<Post> Posts { get; set; } = [];
}