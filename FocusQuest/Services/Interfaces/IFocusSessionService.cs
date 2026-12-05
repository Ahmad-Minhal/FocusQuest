using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public record FocusCompletionResult(
    int SessionId,
    bool IsValid,
    int PlannedMinutes,
    int ActualMinutes,
    int CreditedXp,
    int CurrentStreak,
    BossDamageResult? BossResult,
    string Message);

public interface IFocusSessionService
{
    Task<FocusSession?> GetActiveSessionAsync(int studentId);
    Task<List<FocusSession>> GetSessionHistoryAsync(int studentId, int take = 30);
    Task<FocusSession> StartSessionAsync(int studentId, int plannedMinutes, int? questId);
    Task<FocusCompletionResult> CompleteSessionAsync(int studentId, int sessionId, DateTime? completedAtUtcOverride = null);
    Task<FocusSession> AbandonSessionAsync(int studentId, int sessionId);
}
