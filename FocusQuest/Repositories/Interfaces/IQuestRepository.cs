using FocusQuest.Models;

namespace FocusQuest.Repositories.Interfaces;

public interface IQuestRepository
{
    Task<StudyQuest?> GetByIdWithTopicAndCourseAsync(int questId);
    Task<List<StudyQuest>> GetQuestsByStudentAsync(int studentId);
    Task<List<StudyQuest>> GetPendingQuestsDueWithinDaysAsync(int studentId, DateTime utcNow, int days);
    Task<int> GetQuestXpEarnedTodayAsync(int studentId, DateTime utcTodayStart);
    Task<int> GetCompletedQuestCountAsync(int studentId);
    Task AddAsync(StudyQuest quest);
    Task RemoveAsync(StudyQuest quest);
    Task SaveChangesAsync();
}
