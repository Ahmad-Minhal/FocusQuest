using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Repositories;

public class QuestRepository : IQuestRepository
{
    private readonly AppDbContext _db;

    public QuestRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<StudyQuest?> GetByIdWithTopicAndCourseAsync(int questId) =>
        _db.Quests
            .Include(q => q.Topic)
                .ThenInclude(t => t!.Course)
            .FirstOrDefaultAsync(q => q.QuestId == questId);

    public Task<List<StudyQuest>> GetQuestsByStudentAsync(int studentId) =>
        _db.Quests
            .Include(q => q.Topic)
                .ThenInclude(t => t!.Course)
            .Where(q => q.Topic != null && q.Topic.Course != null && q.Topic.Course.UserId == studentId)
            .OrderBy(q => q.Status)
            .ThenBy(q => q.DeadlineUtc)
            .ToListAsync();

    public Task<List<StudyQuest>> GetPendingQuestsDueWithinDaysAsync(int studentId, DateTime utcNow, int days)
    {
        var cutoff = utcNow.AddDays(days);
        return _db.Quests
            .Include(q => q.Topic)
                .ThenInclude(t => t!.Course)
            .Where(q =>
                q.Status == QuestStatus.Pending &&
                q.Topic != null &&
                q.Topic.Course != null &&
                q.Topic.Course.UserId == studentId &&
                q.DeadlineUtc >= utcNow &&
                q.DeadlineUtc <= cutoff)
            .OrderBy(q => q.DeadlineUtc)
            .ToListAsync();
    }

    public async Task<int> GetQuestXpEarnedTodayAsync(int studentId, DateTime utcTodayStart)
    {
        var total = await _db.Quests
            .Where(q =>
                q.Status == QuestStatus.Completed &&
                q.CompletedAtUtc.HasValue &&
                q.CompletedAtUtc.Value >= utcTodayStart &&
                q.Topic != null &&
                q.Topic.Course != null &&
                q.Topic.Course.UserId == studentId)
            .SumAsync(q => (int?)q.XpReward);

        return total ?? 0;
    }

    public Task<int> GetCompletedQuestCountAsync(int studentId) =>
        _db.Quests.CountAsync(q =>
            q.Status == QuestStatus.Completed &&
            q.Topic != null &&
            q.Topic.Course != null &&
            q.Topic.Course.UserId == studentId);

    public async Task AddAsync(StudyQuest quest) => await _db.Quests.AddAsync(quest);

    public Task RemoveAsync(StudyQuest quest)
    {
        _db.Quests.Remove(quest);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
