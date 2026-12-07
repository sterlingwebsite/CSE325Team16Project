using Microsoft.AspNetCore.Identity;

namespace Team16Project.Data;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }

    public string? Bio { get; set; }

     public ICollection<StudyGroupMember> StudyGroupMemberships { get; set; } = new List<StudyGroupMember>();
}