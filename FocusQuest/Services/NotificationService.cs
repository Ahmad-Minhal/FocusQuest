using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Generates 7, 3, and 1-day countdown reminders for upcoming quest deadlines and exams (FR-43, FR-44, FR-45).
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IQuestRepository _questRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IGamificationRepository _gamificationRepository;

    private static readonly int[] ReminderMilestones = [7, 3, 1];

    public NotificationService(
        IQuestRepository questRepository,
        ICourseRepository courseRepository,
        IGamificationRepository gamificationRepository)
    {
        _questRepository = questRepository;
        _courseRepository = courseRepository;
        _gamificationRepository = gamificationRepository;
    }

    public async Task GenerateDeadlineRemindersAsync(int studentId)
    {
        var utcNow = DateTime.UtcNow;
        var todayStart = utcNow.Date;
        var addedAny = false;

        var upcomingQuests = await _questRepository.GetPendingQuestsDueWithinDaysAsync(studentId, utcNow, 7);
        foreach (var quest in upcomingQuests)
        {
            var daysLeft = Math.Max(1, (int)Math.Ceiling((quest.DeadlineUtc - utcNow).TotalDays));
            var milestone = ReminderMilestones.FirstOrDefault(m => daysLeft <= m);
            if (milestone == 0)
                continue;

            var title = $"Quest Due in {daysLeft} Day(s): {quest.Title}";
            if (!await _gamificationRepository.NotificationExistsAsync(studentId, title, todayStart))
            {
                await _gamificationRepository.AddNotificationAsync(new Notification
                {
                    UserId = studentId,
                    Title = title,
                    Message = $"Complete your {quest.QuestTypeName} quest before {quest.DeadlineUtc:MMM dd, HH:mm} UTC.",
                    Category = "Reminder",
                    CreatedAtUtc = utcNow
                });
                addedAny = true;
            }
        }

        var bosses = await _courseRepository.GetExamBossesByStudentAsync(studentId);
        foreach (var boss in bosses.Where(b => !b.IsDefeated && b.ExamDateUtc >= utcNow))
        {
            var daysLeft = Math.Max(1, (int)Math.Ceiling((boss.ExamDateUtc - utcNow).TotalDays));
            if (daysLeft <= 7)
            {
                var title = $"Exam Countdown ({daysLeft}d): {boss.ExamTitle}";
                if (!await _gamificationRepository.NotificationExistsAsync(studentId, title, todayStart))
                {
                    await _gamificationRepository.AddNotificationAsync(new Notification
                    {
                        UserId = studentId,
                        Title = title,
                        Message = $"Boss still has {boss.BossHealth} HP remaining ({boss.ReadinessPercentage}% ready).",
                        Category = "Exam",
                        CreatedAtUtc = utcNow
                    });
                    addedAny = true;
                }
            }
        }

        if (addedAny)
        {
            await _gamificationRepository.SaveChangesAsync();
        }
    }

    public Task<List<Notification>> GetUserNotificationsAsync(int userId, int take = 20) =>
        _gamificationRepository.GetNotificationsForUserAsync(userId, take);

    public async Task MarkAllReadAsync(int userId)
    {
        await _gamificationRepository.MarkAllNotificationsReadAsync(userId);
        await _gamificationRepository.SaveChangesAsync();
    }
}
