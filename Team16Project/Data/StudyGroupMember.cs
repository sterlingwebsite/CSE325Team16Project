using System.ComponentModel.DataAnnotations;

namespace Team16Project.Data;

public class StudyGroupMember
{
    public int StudyGroupId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public StudyGroup StudyGroup { get; set; } = null!;

    public ApplicationUser User { get; set; } = null!;
}