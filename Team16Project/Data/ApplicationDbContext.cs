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

    public DbSet<StudyGroupMember> StudyGroupMembers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<StudyGroup>()
            .HasOne(sg => sg.Course)
            .WithMany(c => c.StudyGroups)
            .HasForeignKey(sg => sg.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StudyGroupMember>()
            .HasKey(member => new { member.StudyGroupId, member.UserId });

        builder.Entity<StudyGroupMember>()
            .HasOne(member => member.StudyGroup)
            .WithMany(group => group.Members)
            .HasForeignKey(member => member.StudyGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<StudyGroupMember>()
            .HasOne(member => member.User)
            .WithMany(user => user.StudyGroupMemberships)
            .HasForeignKey(member => member.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            }
}