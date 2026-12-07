using System.ComponentModel.DataAnnotations;

namespace Team16Project.Data;

public class StudyGroup
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public int CourseId { get; set; }

    public Course Course { get; set; } = null!;

    public DateTime DateTime { get; set; }

    [Required]
    public string MeetingFormat { get; set; } = string.Empty;

    public string? MeetingLink { get; set; }

    public string? Description { get; set; }

    [Required]
    public string CreatorId { get; set; } = string.Empty;

    public ApplicationUser? Creator { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StudyGroupMember> Members { get; set; } = new List<StudyGroupMember>();
}