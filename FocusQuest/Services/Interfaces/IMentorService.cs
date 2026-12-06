using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public record MentorStudentOverview(
    int StudentId,
    string Name,
    string Email,
    int Level,
    int Xp,
    int CurrentStreak,
    int CoursesCount,
    int CompletedQuests,
    int TotalQuests,
    int ValidSessions7Days,
    int ValidMinutes7Days,
    int AverageBossReadiness,
    bool IsAtRisk,
    string RiskReason);

public record MentorDashboardData(
    int TotalStudents,
    int ActiveStudents7Days,
    int AtRiskStudentsCount,
    int AverageClassReadiness,
    int TotalValidFocusMinutes7Days,
    List<MentorStudentOverview> Students,
    List<Challenge> Challenges,
    List<Announcement> Announcements,
    List<LeaderboardEntry> WeeklyLeaderboard);

public interface IMentorService
{
    Task<MentorDashboardData> GetDashboardDataAsync();
    Task<Challenge> PublishChallengeAsync(int mentorId, string mentorName, string title, string? description, int targetXp, DateTime endDateUtc);
    Task<Announcement> PostAnnouncementAsync(int mentorId, string mentorName, string title, string message);
}
