using Microsoft.AspNetCore.Identity;

namespace Team16Project.Data;

public class ApplicationUser : IdentityUser
{
    // Shown on the user profile card and to classmates.
    public string? DisplayName { get; set; }

    // Shown on the user profile card.
    public string? Bio { get; set; }

     public ICollection<StudyGroupMember> StudyGroupMemberships { get; set; } = new List<StudyGroupMember>();
}