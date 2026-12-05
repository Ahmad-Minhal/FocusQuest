using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Repositories;

public class FocusSessionRepository : IFocusSessionRepository
{
    private readonly AppDbContext _db;

    public FocusSessionRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<FocusSession?> GetByIdAsync(int sessionId) =>
        _db.FocusSessions
            .Include(f => f.Quest)
                .ThenInclude(q => q!.Topic)
                    .ThenInclude(t => t!.Course)
            .FirstOrDefaultAsync(f => f.SessionId == sessionId);

    public Task<FocusSession?> GetActiveSessionForStudentAsync(int studentId) =>
        _db.FocusSessions
            .Include(f => f.Quest)
            .FirstOrDefaultAsync(f => f.UserId == studentId && f.Status == FocusSessionStatus.Active);

    public Task<List<FocusSession>> GetSessionsByStudentAsync(int studentId, int take = 50) =>
        _db.FocusSessions
            .Include(f => f.Quest)
            .Where(f => f.UserId == studentId)
            .OrderByDescending(f => f.StartTimeUtc)
            .Take(take)
            .ToListAsync();

    public Task<List<FocusSession>> GetValidSessionsSinceAsync(int studentId, DateTime sinceUtc) =>
        _db.FocusSessions
            .Include(f => f.Quest)
                .ThenInclude(q => q!.Topic)
                    .ThenInclude(t => t!.Course)
            .Where(f => f.UserId == studentId && f.IsValid && f.StartTimeUtc >= sinceUtc)
            .OrderBy(f => f.StartTimeUtc)
            .ToListAsync();

    public async Task<int> GetSessionXpEarnedTodayAsync(int studentId, DateTime utcTodayStart)
    {
        var total = await _db.FocusSessions
            .Where(f =>
                f.UserId == studentId &&
                f.IsValid &&
                f.EndTimeUtc.HasValue &&
                f.EndTimeUtc.Value >= utcTodayStart)
            .SumAsync(f => (int?)f.XpAwarded);

        return total ?? 0;
    }

    public Task<int> GetValidSessionCountAsync(int studentId) =>
        _db.FocusSessions.CountAsync(f => f.UserId == studentId && f.IsValid);

    public async Task AddAsync(FocusSession session) => await _db.FocusSessions.AddAsync(session);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
