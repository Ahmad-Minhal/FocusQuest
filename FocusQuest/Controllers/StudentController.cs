using FocusQuest.Exceptions;
using FocusQuest.Helpers;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FocusQuest.Controllers;

[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly ICourseService _courseService;
    private readonly IQuestService _questService;
    private readonly IFocusSessionService _focusService;
    private readonly IBadgeService _badgeService;
    private readonly INotificationService _notificationService;
    private readonly IAnalyticsService _analyticsService;
    private readonly IQuestRepository _questRepository;
    private readonly IFocusSessionRepository _sessionRepository;
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IAdminRepository _adminRepository;

    public StudentController(
        IUserRepository userRepository,
        ICourseService courseService,
        IQuestService questService,
        IFocusSessionService focusService,
        IBadgeService badgeService,
        INotificationService notificationService,
        IAnalyticsService analyticsService,
        IQuestRepository questRepository,
        IFocusSessionRepository sessionRepository,
        IGamificationRepository gamificationRepository,
        IAdminRepository adminRepository)
    {
        _userRepository = userRepository;
        _courseService = courseService;
        _questService = questService;
        _focusService = focusService;
        _badgeService = badgeService;
        _notificationService = notificationService;
        _analyticsService = analyticsService;
        _questRepository = questRepository;
        _sessionRepository = sessionRepository;
        _gamificationRepository = gamificationRepository;
        _adminRepository = adminRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var studentId = User.GetUserId();
        var student = await _userRepository.GetStudentByIdAsync(studentId)
            ?? throw new RecordNotFoundException("Student", studentId);

        await _notificationService.GenerateDeadlineRemindersAsync(studentId);

        var todayStart = DateTime.UtcNow.Date;
        var rules = await _adminRepository.GetRuleConfigAsync();
        var xpToday = await _questRepository.GetQuestXpEarnedTodayAsync(studentId, todayStart)
                    + await _sessionRepository.GetSessionXpEarnedTodayAsync(studentId, todayStart);

        var allQuests = await _questService.GetStudentQuestsAsync(studentId);
        var analytics = await _analyticsService.GetStudentAnalyticsAsync(studentId);

        var model = new StudentDashboardViewModel
        {
            Student = student,
            XpEarnedToday = xpToday,
            DailyXpCap = rules.DailyXpCap,
            ActiveSession = await _focusService.GetActiveSessionAsync(studentId),
            Courses = await _courseService.GetStudentCoursesAsync(studentId),
            ExamBosses = await _courseService.GetStudentExamBossesAsync(studentId),
            PendingQuests = allQuests.Where(q => q.Status == QuestStatus.Pending).Take(6).ToList(),
            EarnedBadges = await _badgeService.GetStudentBadgesAsync(studentId),
            Notifications = await _notificationService.GetUserNotificationsAsync(studentId, 8),
            Announcements = await _gamificationRepository.GetRecentAnnouncementsAsync(5),
            TopLeaderboard = await _analyticsService.GetWeeklyLeaderboardAsync(5),
            DailyStudyMinutes = analytics.DailyStudyMinutes,
            TotalValidMinutesLast7Days = analytics.TotalValidMinutesLast7Days,
            AverageBossReadiness = analytics.AverageBossReadiness
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkNotificationsRead()
    {
        var studentId = User.GetUserId();
        await _notificationService.MarkAllReadAsync(studentId);
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpGet]
    public async Task<IActionResult> PendingMentorPopups()
    {
        var studentId = User.GetUserId();
        var alerts = await _gamificationRepository.GetUnreadMentorAlertsAsync(studentId);

        var payload = alerts.Select(a => new
        {
            notificationId = a.NotificationId,
            title = a.Title,
            message = a.Message,
            category = a.Category,
            createdAtIso = DateTime.SpecifyKind(a.CreatedAtUtc, DateTimeKind.Utc).ToString("O")
        });

        return Json(payload);
    }

    [HttpPost]
    public async Task<IActionResult> MarkMentorPopupsRead()
    {
        var studentId = User.GetUserId();
        await _gamificationRepository.MarkMentorAlertsReadAsync(studentId);
        await _gamificationRepository.SaveChangesAsync();
        return Ok(new { cleared = true });
    }
}
