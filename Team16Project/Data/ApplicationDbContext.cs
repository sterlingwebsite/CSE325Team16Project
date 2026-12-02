using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Team16Project.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudyGroup> StudyGroups { get; set; }

    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<StudyGroup>()
            .HasOne(sg => sg.Course)
            .WithMany(c => c.StudyGroups)
            .HasForeignKey(sg => sg.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}