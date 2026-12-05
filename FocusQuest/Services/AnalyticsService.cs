using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Computes daily/weekly study charts and weekly XP leaderboard rankings using
/// Dictionary, List, LINQ, and foreach iteration (Proposal Section 8).
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private readonly IFocusSessionRepository _sessionRepository;
    private readonly IQuestRepository _questRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUserRepository _userRepository;

    public AnalyticsService(
        IFocusSessionRepository sessionRepository,
        IQuestRepository questRepository,
        ICourseRepository courseRepository,
        IUserRepository userRepository)
    {
        _sessionRepository = sessionRepository;
        _questRepository = questRepository;
        _courseRepository = courseRepository;
        _userRepository = userRepository;
    }

    public async Task<StudentAnalyticsSummary> GetStudentAnalyticsAsync(int studentId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startDate = today.AddDays(-6);
        var sinceUtc = startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var validSessions = await _sessionRepository.GetValidSessionsSinceAsync(studentId, sinceUtc);
        var quests = await _questRepository.GetQuestsByStudentAsync(studentId);
        var bosses = await _courseRepository.GetExamBossesByStudentAsync(studentId);

        // Dictionary for daily study minutes across the last 7 days.
        var dailyMinutesByDate = new Dictionary<DateOnly, int>();
        for (var i = 0; i < 7; i++)
        {
            dailyMinutesByDate[startDate.AddDays(i)] = 0;
        }

        var courseMinutes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var session in validSessions)
        {
            var day = DateOnly.FromDateTime(session.StartTimeUtc);
            if (dailyMinutesByDate.ContainsKey(day))
            {
                dailyMinutesByDate[day] += session.ActualDurationMinutes;
            }

            var courseName = session.Quest?.Topic?.Course?.CourseName ?? "General Study";
            courseMinutes[courseName] = courseMinutes.GetValueOrDefault(courseName) + session.ActualDurationMinutes;
        }

        var formattedDaily = dailyMinutesByDate.ToDictionary(
            kvp => kvp.Key.ToString("ddd dd"),
            kvp => kvp.Value);

        var totalMinutes = dailyMinutesByDate.Values.Sum();
        var completedQuests = quests.Count(q => q.Status == QuestStatus.Completed);
        var pendingQuests = quests.Count(q => q.Status == QuestStatus.Pending);
        var avgReadiness = bosses.Count > 0
            ? (int)Math.Round(bosses.Average(b => b.ReadinessPercentage))
            : 0;

        return new StudentAnalyticsSummary(
            formattedDaily,
            courseMinutes,
            totalMinutes,
            completedQuests,
            pendingQuests,
            avgReadiness);
    }

    public async Task<List<LeaderboardEntry>> GetWeeklyLeaderboardAsync(int take = 10)
    {
        var weekStart = DateTime.UtcNow.AddDays(-7);
        var students = await _userRepository.GetAllStudentsWithProgressAsync();

        var scored = new List<(Student Student, int WeeklyXp)>();
        foreach (var student in students)
        {
            var questXp = student.Courses
                .SelectMany(c => c.Topics)
                .SelectMany(t => t.Quests)
                .Where(q => q.Status == QuestStatus.Completed && q.CompletedAtUtc >= weekStart)
                .Sum(q => q.XpReward);

            var sessionXp = student.FocusSessions
                .Where(s => s.IsValid && s.EndTimeUtc >= weekStart)
                .Sum(s => s.XpAwarded);

            scored.Add((student, questXp + sessionXp));
        }

        return scored
            .OrderByDescending(x => x.WeeklyXp)
            .ThenByDescending(x => x.Student.Xp)
            .Take(take)
            .Select((item, index) => new LeaderboardEntry(
                index + 1,
                item.Student.UserId,
                item.Student.Name,
                item.WeeklyXp,
                item.Student.Xp,
                item.Student.Level,
                item.Student.CurrentStreak))
            .ToList();
    }
}
