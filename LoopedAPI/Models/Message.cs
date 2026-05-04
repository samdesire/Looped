namespace LoopedAPI.Models;

public class Message
{
    public int Id { get; set; }
    public required int SenderId { get; set; }
    public User? Sender { get; set; }

    public int? ClubId { get; set; }
    public Club? Club { get; set; }

    public int? RecipientId { get; set; }
    public User? Recipient { get; set; }

    public required string Content { get; set; }
    public bool Seen { get; set; } = false;
    public DateTime? SeenAt { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}