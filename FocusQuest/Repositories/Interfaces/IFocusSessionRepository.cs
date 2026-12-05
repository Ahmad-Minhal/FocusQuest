using FocusQuest.Models;

namespace FocusQuest.Repositories.Interfaces;

public interface IFocusSessionRepository
{
    Task<FocusSession?> GetByIdAsync(int sessionId);
    Task<FocusSession?> GetActiveSessionForStudentAsync(int studentId);
    Task<List<FocusSession>> GetSessionsByStudentAsync(int studentId, int take = 50);
    Task<List<FocusSession>> GetValidSessionsSinceAsync(int studentId, DateTime sinceUtc);
    Task<int> GetSessionXpEarnedTodayAsync(int studentId, DateTime utcTodayStart);
    Task<int> GetValidSessionCountAsync(int studentId);
    Task AddAsync(FocusSession session);
    Task SaveChangesAsync();
}
