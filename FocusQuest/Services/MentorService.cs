using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Provides class-level exam readiness monitoring, at-risk student detection,
/// timed study challenges, and real-time mentor announcements.
/// </summary>
public class MentorService : IMentorService
{
    private readonly IUserRepository _userRepository;
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IChallengeService _challengeService;
    private readonly IAnalyticsService _analyticsService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public MentorService(
        IUserRepository userRepository,
        IGamificationRepository gamificationRepository,
        IChallengeService challengeService,
        IAnalyticsService analyticsService,
        IRealtimeNotifier realtimeNotifier)
    {
        _userRepository = userRepository;
        _gamificationRepository = gamificationRepository;
        _challengeService = challengeService;
        _analyticsService = analyticsService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<MentorDashboardData> GetDashboardDataAsync()
    {
        var utcNow = DateTime.UtcNow;
        var sevenDaysAgo = utcNow.AddDays(-7);

        var students = await _userRepository.GetAllStudentsWithProgressAsync();
        var challenges = await _challengeService.GetAllChallengesAsync();
        var announcements = await _gamificationRepository.GetRecentAnnouncementsAsync(12);
        var leaderboard = await _analyticsService.GetWeeklyLeaderboardAsync(10);

        var overviews = new List<MentorStudentOverview>();
        var totalValidMinutesAll = 0;

        foreach (var student in students)
        {
            var allQuests = student.Courses
                .SelectMany(c => c.Topics)
                .SelectMany(t => t.Quests)
                .ToList();

            var completedQuests = allQuests.Count(q => q.Status == QuestStatus.Completed);
            var validRecentSessions = student.FocusSessions
                .Where(s => s.Status == FocusSessionStatus.CompletedValid && s.StartTimeUtc >= sevenDaysAgo)
                .ToList();

            var validMinutes7Days = validRecentSessions.Sum(s => s.ActualDurationMinutes);
            totalValidMinutesAll += validMinutes7Days;

            var avgReadiness = student.ExamBosses.Any()
                ? (int)Math.Round(student.ExamBosses.Average(b => b.ReadinessPercentage))
                : 0;

            var urgentLowBoss = student.ExamBosses.FirstOrDefault(b =>
                !b.IsDefeated &&
                b.ExamDateUtc >= utcNow &&
                (b.ExamDateUtc - utcNow).TotalDays <= 7 &&
                b.ReadinessPercentage < 50);

            var isAtRisk = false;
            var riskReason = "On Track";

            if (urgentLowBoss is not null)
            {
                isAtRisk = true;
                riskReason = $"Urgent exam '{urgentLowBoss.ExamTitle}' at {urgentLowBoss.ReadinessPercentage}% readiness";
            }
            else if (validMinutes7Days == 0 && completedQuests == 0)
            {
                isAtRisk = true;
                riskReason = "No validated study activity in last 7 days";
            }

            overviews.Add(new MentorStudentOverview(
                student.UserId,
                student.Name,
                student.Email,
                student.Level,
                student.Xp,
                student.CurrentStreak,
                student.Courses.Count,
                completedQuests,
                allQuests.Count,
                validRecentSessions.Count,
                validMinutes7Days,
                avgReadiness,
                isAtRisk,
                riskReason));
        }

        var activeCount = overviews.Count(o => o.ValidSessions7Days > 0 || o.CompletedQuests > 0);
        var atRiskCount = overviews.Count(o => o.IsAtRisk);
        var avgClassReadiness = overviews.Any()
            ? (int)Math.Round(overviews.Average(o => o.AverageBossReadiness))
            : 0;

        return new MentorDashboardData(
            overviews.Count,
            activeCount,
            atRiskCount,
            avgClassReadiness,
            totalValidMinutesAll,
            overviews.OrderByDescending(o => o.IsAtRisk).ThenByDescending(o => o.Xp).ToList(),
            challenges,
            announcements,
            leaderboard);
    }

    public async Task<Challenge> PublishChallengeAsync(
        int mentorId,
        string mentorName,
        string title,
        string? description,
        int targetXp,
        DateTime endDateUtc)
    {
        var challenge = await _challengeService.CreateChallengeAsync(
            mentorId,
            title,
            description,
            targetXp,
            endDateUtc);

        // Persist an unread popup notification for every Student so they receive it with sound when opening their account.
        var allUsers = await _userRepository.GetAllUsersAsync();
        var utcNow = DateTime.UtcNow;
        var notifTitle = Truncate($"New Challenge by {mentorName}: {challenge.Title}", 150);
        var descSuffix = string.IsNullOrWhiteSpace(challenge.Description) ? "" : $" — {challenge.Description}";
        var notifBody = Truncate($"Target: {challenge.TargetXp} XP{descSuffix}", 500);

        foreach (var student in allUsers.OfType<Student>())
        {
            await _gamificationRepository.AddNotificationAsync(new Notification
            {
                UserId = student.UserId,
                Title = notifTitle,
                Message = notifBody,
                Category = "MentorChallenge",
                IsRead = false,
                CreatedAtUtc = utcNow
            });
        }
        await _gamificationRepository.SaveChangesAsync();

        await _realtimeNotifier.NotifyNewChallengeAsync(mentorName, challenge.Title, challenge.TargetXp);
        return challenge;
    }

    public async Task<Announcement> PostAnnouncementAsync(
        int mentorId,
        string mentorName,
        string title,
        string message)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ValidationException("Announcement title is required.", nameof(title));

        if (string.IsNullOrWhiteSpace(message))
            throw new ValidationException("Announcement message is required.", nameof(message));

        var utcNow = DateTime.UtcNow;
        var announcement = new Announcement
        {
            MentorId = mentorId,
            Title = title.Trim(),
            Message = message.Trim(),
            CreatedAtUtc = utcNow
        };

        await _gamificationRepository.AddAnnouncementAsync(announcement);

        // Persist an unread popup notification for every Student so they get a popup + sound upon login as well as live.
        var allUsers = await _userRepository.GetAllUsersAsync();
        var notifTitle = Truncate($"Message from Mentor {mentorName}: {announcement.Title}", 150);
        var notifBody = Truncate(announcement.Message, 500);

        foreach (var student in allUsers.OfType<Student>())
        {
            await _gamificationRepository.AddNotificationAsync(new Notification
            {
                UserId = student.UserId,
                Title = notifTitle,
                Message = notifBody,
                Category = "MentorMessage",
                IsRead = false,
                CreatedAtUtc = utcNow
            });
        }

        await _gamificationRepository.SaveChangesAsync();

        await _realtimeNotifier.NotifyClassAnnouncementAsync(mentorName, announcement.Title, announcement.Message);
        return announcement;
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..(maxLength - 3)] + "...";
}
