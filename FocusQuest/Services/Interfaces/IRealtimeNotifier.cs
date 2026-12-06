namespace FocusQuest.Services.Interfaces;

/// <summary>
/// Abstraction over SignalR broadcasting so services remain cleanly testable.
/// </summary>
public interface IRealtimeNotifier
{
    Task NotifyBossHpChangedAsync(
        int studentId,
        int examId,
        string examTitle,
        int remainingHealth,
        int readinessPercentage,
        bool isDefeated);

    Task NotifyLeaderboardUpdatedAsync(string studentName, int xpGained);

    Task NotifyUserToastAsync(int userId, string title, string message, string variant = "ember");

    Task NotifyClassAnnouncementAsync(string mentorName, string title, string message);

    Task NotifyNewChallengeAsync(string mentorName, string challengeTitle, int targetXp);
}
