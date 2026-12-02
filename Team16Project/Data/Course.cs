using System.ComponentModel.DataAnnotations;

namespace Team16Project.Data;

public class Course
{
    public int Id { get; set; }

    [Required]
    public string Code { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    public ICollection<StudyGroup> StudyGroups { get; set; } = new List<StudyGroup>();
}