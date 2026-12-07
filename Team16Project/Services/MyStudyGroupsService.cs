using Microsoft.EntityFrameworkCore;
using Team16Project.Data;

namespace Team16Project.Services;

public enum MyGroupRole
{
    Created,
    Joined
}

public record MyStudyGroup(StudyGroup Group, MyGroupRole Role);

/// <summary>
/// The study groups that belong to a user: the ones they created and the ones they joined.
/// Used by the profile page and the calendar so both stay in sync.
/// </summary>
public class MyStudyGroupsService
{
    private readonly ApplicationDbContext _db;

    public MyStudyGroupsService(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Returns the user's created and joined groups, ordered by meeting time.
    /// Pass fromUtc/toUtc to limit the results to a date range (toUtc is exclusive).
    /// </summary>
    public async Task<List<MyStudyGroup>> GetForUserAsync(string userId, DateTime? fromUtc = null, DateTime? toUtc = null)
    {
        var created = await InRange(_db.StudyGroups.Where(g => g.CreatorId == userId), fromUtc, toUtc)
            .Include(g => g.Course)
            .AsNoTracking()
            .ToListAsync();

        var joined = await GetJoinedGroupsAsync(userId, fromUtc, toUtc);

        var createdIds = created.Select(g => g.Id).ToHashSet();

        return created.Select(g => new MyStudyGroup(g, MyGroupRole.Created))
            .Concat(joined
                .Where(g => !createdIds.Contains(g.Id))
                .Select(g => new MyStudyGroup(g, MyGroupRole.Joined)))
            .OrderBy(m => m.Group.DateTime)
            .ToList();
    }

    /// <summary>
    /// Groups the user has joined. Joining isn't built yet, so this returns no groups.
    /// Once a membership table exists, query it here (with the same date range and
    /// Include(g => g.Course)) and joined groups will appear on the profile and calendar.
    /// </summary>
    private Task<List<StudyGroup>> GetJoinedGroupsAsync(
    string userId,
    DateTime? fromUtc,
    DateTime? toUtc)
{
    return InRange(
            _db.StudyGroups
                .Where(g => g.Members.Any(m => m.UserId == userId)),
            fromUtc,
            toUtc)
        .Include(g => g.Course)
        .AsNoTracking()
        .ToListAsync();
}
    private static IQueryable<StudyGroup> InRange(IQueryable<StudyGroup> query, DateTime? fromUtc, DateTime? toUtc)
    {
        if (fromUtc.HasValue)
        {
            query = query.Where(g => g.DateTime >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(g => g.DateTime < toUtc.Value);
        }

        return query;
    }
}
