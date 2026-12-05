using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public record LeaderboardEntry(
    int Rank,
    int StudentId,
    string Name,
    int WeeklyXp,
    int TotalXp,
    int Level,
    int Streak);

public record StudentAnalyticsSummary(
    Dictionary<string, int> DailyStudyMinutes,
    Dictionary<string, int> CourseStudyMinutes,
    int TotalValidMinutesLast7Days,
    int TotalCompletedQuests,
    int TotalPendingQuests,
    int AverageBossReadiness);

public interface IAnalyticsService
{
    Task<StudentAnalyticsSummary> GetStudentAnalyticsAsync(int studentId);
    Task<List<LeaderboardEntry>> GetWeeklyLeaderboardAsync(int take = 10);
}

public interface IChallengeService
{
    Task<List<Challenge>> GetAllChallengesAsync();
    Task<Challenge> CreateChallengeAsync(int mentorId, string title, string? description, int targetXp, DateTime endDateUtc);
    Task JoinChallengeAsync(int studentId, int challengeId);
}

public interface INotificationService
{
    Task GenerateDeadlineRemindersAsync(int studentId);
    Task<List<Notification>> GetUserNotificationsAsync(int userId, int take = 20);
    Task MarkAllReadAsync(int userId);
}
