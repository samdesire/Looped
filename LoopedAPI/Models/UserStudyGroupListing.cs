using LoopedAPI.Utilities;

namespace LoopedAPI.Models;

public class UserStudyGroupListing : ISoftDeletable
{
    public Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public required Guid OwnerId { get; set; }
    public required Guid StudyGroupListingId { get; set; }
    public required DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedOnUtc { get; set; }
}