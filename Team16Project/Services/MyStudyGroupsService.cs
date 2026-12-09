using Microsoft.EntityFrameworkCore;
using Team16Project.Data;

namespace Team16Project.Services;

public enum MyGroupRole
{
    Created,
    Joined
}

public record MyStudyGroup(StudyGroup Group, MyGroupRole Role);

public class MyStudyGroupsService
{
    private readonly ApplicationDbContext _db;

    public MyStudyGroupsService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<MyStudyGroup>> GetForUserAsync(string userId, DateTime? fromUtc = null, DateTime? toUtc = null)
    {
        var created = await InRange(_db.StudyGroups.Where(g => g.CreatorId == userId), fromUtc, toUtc)
            .Include(g => g.Course)
            .AsNoTracking()
            .ToListAsync();

        var joined = await GetJoinedGroupsAsync(userId, fromUtc, toUtc);

        return created.Select(g => new MyStudyGroup(g, MyGroupRole.Created))
            .Concat(joined.Select(g => new MyStudyGroup(g, MyGroupRole.Joined)))
            .OrderBy(m => m.Group.DateTime)
            .ToList();
    }
    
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
