using LoopedAPI.Models;

namespace LoopedAPI.Projections;

public class StudyGroupListingProjection
{
    public required string SubjectName { get; set; }
    public required string CourseCode { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Location { get; set; }
    public required DateTime? MeetingTime { get; set; }

    public static StudyGroupListingProjection FromGroupListing(StudyGroupListing l)
    {
        return new StudyGroupListingProjection
        {
            SubjectName = l.SubjectName,
            CourseCode = l.CourseCode,
            Title = l.Title,
            Description = l.Description,
            Location = l.Location,
            MeetingTime = l.MeetingTime
        };
    }
}