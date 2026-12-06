using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Handles study quest creation and polymorphic completion.
/// Operates solely on the abstract StudyQuest base type, invoking overridden
/// CalculateXp() and CalculateBossDamage() methods without type conditionals.
/// </summary>
public class QuestService : IQuestService
{
    private readonly IQuestRepository _questRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFocusSessionRepository _sessionRepository;
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly IBossBattleService _bossBattleService;
    private readonly IBadgeService _badgeService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public QuestService(
        IQuestRepository questRepository,
        ICourseRepository courseRepository,
        IUserRepository userRepository,
        IFocusSessionRepository sessionRepository,
        IGamificationRepository gamificationRepository,
        IAdminRepository adminRepository,
        IBossBattleService bossBattleService,
        IBadgeService badgeService,
        IRealtimeNotifier realtimeNotifier)
    {
        _questRepository = questRepository;
        _courseRepository = courseRepository;
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _gamificationRepository = gamificationRepository;
        _adminRepository = adminRepository;
        _bossBattleService = bossBattleService;
        _badgeService = badgeService;
        _realtimeNotifier = realtimeNotifier;
    }

    public Task<List<StudyQuest>> GetStudentQuestsAsync(int studentId) =>
        _questRepository.GetQuestsByStudentAsync(studentId);

    public async Task<StudyQuest> CreateQuestAsync(
        int studentId,
        int topicId,
        string title,
        string? description,
        string questType,
        DateTime deadlineUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ValidationException("Quest title is required.", nameof(title));

        if (deadlineUtc <= DateTime.UtcNow)
            throw new RuleViolationException(
                "Please enter a valid quest deadline. Quest deadlines cannot be in the past.",
                "PAST_QUEST_DEADLINE");

        var topic = await _courseRepository.GetTopicWithCourseAsync(topicId);
        if (topic is null || topic.Course is null || topic.Course.UserId != studentId)
            throw new RecordNotFoundException("Topic", topicId);

        StudyQuest quest = questType?.Trim() switch
        {
            "Practice" => new PracticeQuest(),
            "Revision" => new RevisionQuest(),
            "Reading" => new ReadingQuest(),
            _ => throw new ValidationException("Quest type must be Reading, Practice, or Revision.", nameof(questType))
        };

        quest.TopicId = topic.TopicId;
        quest.Title = title.Trim();
        quest.Description = description?.Trim();
        quest.DeadlineUtc = deadlineUtc;
        quest.CreatedAtUtc = DateTime.UtcNow;

        await _questRepository.AddAsync(quest);
        await _questRepository.SaveChangesAsync();

        return quest;
    }

    public async Task<QuestCompletionResult> CompleteQuestAsync(int studentId, int questId)
    {
        var quest = await _questRepository.GetByIdWithTopicAndCourseAsync(questId);
        if (quest is null || quest.Topic?.Course is null || quest.Topic.Course.UserId != studentId)
            throw new RecordNotFoundException("StudyQuest", questId);

        var student = await _userRepository.GetStudentByIdAsync(studentId)
            ?? throw new RecordNotFoundException("Student", studentId);

        var utcNow = DateTime.UtcNow;
        var todayStart = utcNow.Date;
        var rules = await _adminRepository.GetRuleConfigAsync();
        var xpEarnedToday = await _questRepository.GetQuestXpEarnedTodayAsync(studentId, todayStart)
                          + await _sessionRepository.GetSessionXpEarnedTodayAsync(studentId, todayStart);

        // Guard duplicate completion before mutating student XP/Coins (BR-05, T10).
        if (quest.Status == QuestStatus.Completed)
            throw new RuleViolationException(
                "This quest has already been completed and cannot be completed again.",
                "QUEST_ALREADY_COMPLETED");

        // AFTER REFACTORING: polymorphic calls through abstract StudyQuest base class.
        var requestedXp = quest.CalculateXp();
        var bossDamage = quest.CalculateBossDamage();

        var creditedXp = student.AddXp(requestedXp, xpEarnedToday, rules.DailyXpCap);
        quest.MarkCompleted(utcNow, creditedXp);

        var bossResult = await _bossBattleService.ApplyCourseDamageAsync(
            student,
            quest.Topic.CourseId,
            bossDamage);

        // Propagate valid XP earned into active challenges the student joined.
        if (creditedXp > 0)
        {
            var memberships = await _gamificationRepository.GetActiveMembershipsForStudentAsync(studentId, utcNow);
            foreach (var membership in memberships)
            {
                membership.AddProgressXp(creditedXp);
            }
        }

        await _questRepository.SaveChangesAsync();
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

        return new QuestCompletionResult(
            quest.QuestId,
            quest.Title,
            quest.QuestTypeName,
            creditedXp,
            student.Xp,
            student.Coins,
            bossResult);
    }

    public async Task DeleteQuestAsync(int studentId, int questId)
    {
        var quest = await _questRepository.GetByIdWithTopicAndCourseAsync(questId);
        if (quest is null || quest.Topic?.Course is null || quest.Topic.Course.UserId != studentId)
            throw new RecordNotFoundException("StudyQuest", questId);

        await _questRepository.RemoveAsync(quest);
        await _questRepository.SaveChangesAsync();
    }
}
