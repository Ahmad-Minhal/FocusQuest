using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Manages server-synchronized Pomodoro focus sessions.
/// Enforces BR-06 (15-60 min), BR-07 (80% minimum completion), BR-08 (no overlap),
/// BR-09 (abandoned sessions give no reward), BR-12 (daily XP cap), and streak updates.
/// </summary>
public class FocusSessionService : IFocusSessionService
{
    private readonly IFocusSessionRepository _sessionRepository;
    private readonly IQuestRepository _questRepository;
    private readonly IUserRepository _userRepository;
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly IBossBattleService _bossBattleService;
    private readonly IBadgeService _badgeService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public FocusSessionService(
        IFocusSessionRepository sessionRepository,
        IQuestRepository questRepository,
        IUserRepository userRepository,
        IGamificationRepository gamificationRepository,
        IAdminRepository adminRepository,
        IBossBattleService bossBattleService,
        IBadgeService badgeService,
        IRealtimeNotifier realtimeNotifier)
    {
        _sessionRepository = sessionRepository;
        _questRepository = questRepository;
        _userRepository = userRepository;
        _gamificationRepository = gamificationRepository;
        _adminRepository = adminRepository;
        _bossBattleService = bossBattleService;
        _badgeService = badgeService;
        _realtimeNotifier = realtimeNotifier;
    }

    public Task<FocusSession?> GetActiveSessionAsync(int studentId) =>
        _sessionRepository.GetActiveSessionForStudentAsync(studentId);

    public Task<List<FocusSession>> GetSessionHistoryAsync(int studentId, int take = 30) =>
        _sessionRepository.GetSessionsByStudentAsync(studentId, take);

    public async Task<FocusSession> StartSessionAsync(int studentId, int plannedMinutes, int? questId)
    {
        var rules = await _adminRepository.GetRuleConfigAsync();
        if (plannedMinutes < rules.MinSessionMinutes || plannedMinutes > rules.MaxSessionMinutes)
            throw new ValidationException(
                $"Focus session duration must be between {rules.MinSessionMinutes} and {rules.MaxSessionMinutes} minutes.",
                nameof(plannedMinutes));

        var existingActive = await _sessionRepository.GetActiveSessionForStudentAsync(studentId);
        if (existingActive is not null)
            throw new RuleViolationException(
                "You already have an active focus session running. Complete or abandon it before starting another session.",
                "OVERLAPPING_FOCUS_SESSION");

        if (questId.HasValue)
        {
            var quest = await _questRepository.GetByIdWithTopicAndCourseAsync(questId.Value);
            if (quest is null || quest.Topic?.Course is null || quest.Topic.Course.UserId != studentId)
                throw new RecordNotFoundException("StudyQuest", questId.Value);

            if (quest.Status == QuestStatus.Completed)
                throw new RuleViolationException(
                    "Cannot link a new focus session to a quest that is already completed.",
                    "QUEST_ALREADY_COMPLETED");
        }

        var session = new FocusSession
        {
            UserId = studentId,
            QuestId = questId,
            PlannedDurationMinutes = plannedMinutes,
            StartTimeUtc = DateTime.UtcNow
        };

        await _sessionRepository.AddAsync(session);
        await _sessionRepository.SaveChangesAsync();
        return session;
    }

    public async Task<FocusCompletionResult> CompleteSessionAsync(
        int studentId,
        int sessionId,
        DateTime? completedAtUtcOverride = null)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session is null || session.UserId != studentId)
            throw new RecordNotFoundException("FocusSession", sessionId);

        var student = await _userRepository.GetStudentByIdAsync(studentId)
            ?? throw new RecordNotFoundException("Student", studentId);

        var rules = await _adminRepository.GetRuleConfigAsync();
        var utcNow = completedAtUtcOverride ?? DateTime.UtcNow;
        var minRatio = rules.MinSessionCompletionPercent / 100.0;

        var isValid = session.Complete(utcNow, minRatio);
        if (!isValid)
        {
            await _sessionRepository.SaveChangesAsync();
            return new FocusCompletionResult(
                session.SessionId,
                false,
                session.PlannedDurationMinutes,
                session.ActualDurationMinutes,
                0,
                student.CurrentStreak,
                null,
                $"Your focus session ({session.ActualDurationMinutes}/{session.PlannedDurationMinutes} min) does not meet the minimum {rules.MinSessionCompletionPercent}% completion requirement. No XP or coins were awarded.");
        }

        var todayStart = utcNow.Date;
        var xpEarnedToday = await _questRepository.GetQuestXpEarnedTodayAsync(studentId, todayStart)
                          + await _sessionRepository.GetSessionXpEarnedTodayAsync(studentId, todayStart);

        var requestedXp = session.PlannedDurationMinutes;
        var creditedXp = student.AddXp(requestedXp, xpEarnedToday, rules.DailyXpCap);
        session.RecordXpAwarded(creditedXp);
        student.UpdateStreak(DateOnly.FromDateTime(utcNow));

        BossDamageResult? bossResult = null;
        if (session.Quest?.Topic?.CourseId is int courseId)
        {
            var bossDamage = Math.Max(5, session.PlannedDurationMinutes / 3);
            bossResult = await _bossBattleService.ApplyCourseDamageAsync(student, courseId, bossDamage);
        }

        if (creditedXp > 0)
        {
            var memberships = await _gamificationRepository.GetActiveMembershipsForStudentAsync(studentId, utcNow);
            foreach (var membership in memberships)
            {
                membership.AddProgressXp(creditedXp);
            }
        }

        await _sessionRepository.SaveChangesAsync();
        var newlyAwardedBadges = await _badgeService.EvaluateAndAwardBadgesAsync(student);

        if (bossResult is not null)
        {
            await _realtimeNotifier.NotifyBossHpChangedAsync(
                student.UserId,
                bossResult.ExamId,
                bossResult.ExamTitle,
                bossResult.RemainingHealth,
                100 - bossResult.RemainingHealth,
                bossResult.RemainingHealth == 0);
        }

        if (creditedXp > 0)
        {
            await _realtimeNotifier.NotifyLeaderboardUpdatedAsync(student.Name, creditedXp);
        }

        foreach (var badge in newlyAwardedBadges)
        {
            await _realtimeNotifier.NotifyUserToastAsync(
                student.UserId,
                $"Badge Unlocked: {badge.Name}",
                badge.Description,
                "gold");
        }

        var message = $"Focus session validated! +{creditedXp} XP earned. Current streak: {student.CurrentStreak} day(s).";
        if (bossResult is not null)
        {
            message += $" Boss '{bossResult.ExamTitle}' took {bossResult.DamageDealt} damage ({bossResult.RemainingHealth} HP left).";
        }

        return new FocusCompletionResult(
            session.SessionId,
            true,
            session.PlannedDurationMinutes,
            session.ActualDurationMinutes,
            creditedXp,
            student.CurrentStreak,
            bossResult,
            message);
    }

    public async Task<FocusSession> AbandonSessionAsync(int studentId, int sessionId)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session is null || session.UserId != studentId)
            throw new RecordNotFoundException("FocusSession", sessionId);

        session.Abandon(DateTime.UtcNow);
        await _sessionRepository.SaveChangesAsync();
        return session;
    }
}
