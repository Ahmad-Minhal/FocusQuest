using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Evaluates achievement criteria and awards badges using a HashSet of earned badge IDs
/// to guarantee each badge is granted at most once per student (BR-14).
/// </summary>
public class BadgeService : IBadgeService
{
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IQuestRepository _questRepository;
    private readonly IFocusSessionRepository _sessionRepository;
    private readonly ICourseRepository _courseRepository;

    public BadgeService(
        IGamificationRepository gamificationRepository,
        IQuestRepository questRepository,
        IFocusSessionRepository sessionRepository,
        ICourseRepository courseRepository)
    {
        _gamificationRepository = gamificationRepository;
        _questRepository = questRepository;
        _sessionRepository = sessionRepository;
        _courseRepository = courseRepository;
    }

    public async Task<List<Badge>> EvaluateAndAwardBadgesAsync(Student student)
    {
        var allBadges = await _gamificationRepository.GetAllBadgesAsync();
        HashSet<int> earnedBadgeIds = await _gamificationRepository.GetEarnedBadgeIdsAsync(student.UserId);

        var completedQuests = await _questRepository.GetCompletedQuestCountAsync(student.UserId);
        var validSessions = await _sessionRepository.GetValidSessionCountAsync(student.UserId);
        var bosses = await _courseRepository.GetExamBossesByStudentAsync(student.UserId);
        var hasDefeatedBoss = bosses.Any(b => b.IsDefeated);

        var newlyAwarded = new List<Badge>();
        var utcNow = DateTime.UtcNow;

        foreach (var badge in allBadges)
        {
            if (earnedBadgeIds.Contains(badge.BadgeId))
                continue;

            var qualifies = badge.Code switch
            {
                "FIRST_QUEST" => completedQuests >= 1,
                "FIRST_SESSION" => validSessions >= 1,
                "STREAK_3" => student.CurrentStreak >= 3,
                "BOSS_SLAYER" => hasDefeatedBoss,
                "XP_500" => student.Xp >= 500,
                _ => false
            };

            if (!qualifies)
                continue;

            await _gamificationRepository.AddUserBadgeAsync(new UserBadge
            {
                UserId = student.UserId,
                BadgeId = badge.BadgeId,
                EarnedAtUtc = utcNow
            });

            await _gamificationRepository.AddNotificationAsync(new Notification
            {
                UserId = student.UserId,
                Title = $"Badge Unlocked: {badge.Name}",
                Message = badge.Description,
                Category = "Badge",
                CreatedAtUtc = utcNow
            });

            earnedBadgeIds.Add(badge.BadgeId);
            newlyAwarded.Add(badge);
        }

        if (newlyAwarded.Count > 0)
        {
            await _gamificationRepository.SaveChangesAsync();
        }

        return newlyAwarded;
    }

    public Task<List<Badge>> GetAllBadgesAsync() =>
        _gamificationRepository.GetAllBadgesAsync();

    public Task<List<UserBadge>> GetStudentBadgesAsync(int studentId) =>
        _gamificationRepository.GetUserBadgesAsync(studentId);
}
