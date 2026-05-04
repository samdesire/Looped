namespace LoopedAPI.Models;

public class Club
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string? LastAnnouncement { get; set; }
    public DateTime? LastAnnouncementAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Message> Messages { get; set; } = [];
}