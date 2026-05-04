using LoopedAPI.Utilities;
using System.Text.Json.Serialization;

namespace LoopedAPI.Models;

public class StudyGroupListing : ISoftDeletable
{
    public Guid Id { get; set; }
    public required string SubjectName { get; set; }
    public required string CourseCode { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Location { get; set; }

    [JsonConverter(typeof(UtcIsoConverter))]
    public DateTime? MeetingTime { get; set; }
    public int CurrentParticipants { get; set; }
    public int ShareCount { get; set; }
    public int BookmarkCount { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedOnUtc { get; set; }
}
