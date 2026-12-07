using FocusQuest.Models;

namespace FocusQuest.Repositories.Interfaces;

public interface IGamificationRepository
{
    // Badges
    Task<List<Badge>> GetAllBadgesAsync();
    Task<HashSet<int>> GetEarnedBadgeIdsAsync(int studentId);
    Task<List<UserBadge>> GetUserBadgesAsync(int studentId);
    Task AddUserBadgeAsync(UserBadge userBadge);
    Task AddBadgeAsync(Badge badge);

    // Rewards
    Task<List<Reward>> GetActiveRewardsAsync();
    Task<List<Reward>> GetAllRewardsAsync();
    Task<Reward?> GetRewardByIdAsync(int rewardId);
    Task<List<RewardRedemption>> GetRedemptionsByStudentAsync(int studentId);
    Task AddRewardAsync(Reward reward);
    Task AddRedemptionAsync(RewardRedemption redemption);

    // Challenges & Announcements
    Task<List<Challenge>> GetAllChallengesWithMembersAsync();
    Task<Challenge?> GetChallengeByIdAsync(int challengeId);
    Task<List<ChallengeMember>> GetActiveMembershipsForStudentAsync(int studentId, DateTime utcNow);
    Task AddChallengeAsync(Challenge challenge);
    Task AddChallengeMemberAsync(ChallengeMember member);

    Task<List<Announcement>> GetRecentAnnouncementsAsync(int take = 20);
    Task AddAnnouncementAsync(Announcement announcement);

    // Notifications
    Task<List<Notification>> GetNotificationsForUserAsync(int userId, int take = 25);
    Task<List<Notification>> GetUnreadMentorAlertsAsync(int studentId);
    Task<bool> NotificationExistsAsync(int userId, string title, DateTime sinceUtc);
    Task AddNotificationAsync(Notification notification);
    Task MarkAllNotificationsReadAsync(int userId);
    Task MarkMentorAlertsReadAsync(int studentId);

    Task SaveChangesAsync();
}
