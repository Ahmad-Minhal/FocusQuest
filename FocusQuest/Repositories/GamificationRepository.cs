using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Repositories;

public class GamificationRepository : IGamificationRepository
{
    private readonly AppDbContext _db;

    public GamificationRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Badge>> GetAllBadgesAsync() =>
        _db.Badges.OrderBy(b => b.BadgeId).ToListAsync();

    public async Task<HashSet<int>> GetEarnedBadgeIdsAsync(int studentId)
    {
        var ids = await _db.UserBadges
            .Where(ub => ub.UserId == studentId)
            .Select(ub => ub.BadgeId)
            .ToListAsync();

        return new HashSet<int>(ids);
    }

    public Task<List<UserBadge>> GetUserBadgesAsync(int studentId) =>
        _db.UserBadges
            .Include(ub => ub.Badge)
            .Where(ub => ub.UserId == studentId)
            .OrderByDescending(ub => ub.EarnedAtUtc)
            .ToListAsync();

    public async Task AddUserBadgeAsync(UserBadge userBadge) => await _db.UserBadges.AddAsync(userBadge);

    public async Task AddBadgeAsync(Badge badge) => await _db.Badges.AddAsync(badge);

    public Task<List<Reward>> GetActiveRewardsAsync() =>
        _db.Rewards.Where(r => r.IsActive).OrderBy(r => r.CoinCost).ToListAsync();

    public Task<List<Reward>> GetAllRewardsAsync() =>
        _db.Rewards.OrderBy(r => r.CoinCost).ToListAsync();

    public Task<Reward?> GetRewardByIdAsync(int rewardId) =>
        _db.Rewards.FirstOrDefaultAsync(r => r.RewardId == rewardId);

    public Task<List<RewardRedemption>> GetRedemptionsByStudentAsync(int studentId) =>
        _db.RewardRedemptions
            .Include(r => r.Reward)
            .Where(r => r.UserId == studentId)
            .OrderByDescending(r => r.RedeemedAtUtc)
            .ToListAsync();

    public async Task AddRewardAsync(Reward reward) => await _db.Rewards.AddAsync(reward);

    public async Task AddRedemptionAsync(RewardRedemption redemption) => await _db.RewardRedemptions.AddAsync(redemption);

    public Task<List<Challenge>> GetAllChallengesWithMembersAsync() =>
        _db.Challenges
            .Include(c => c.Mentor)
            .Include(c => c.Members)
                .ThenInclude(m => m.Student)
            .OrderByDescending(c => c.StartDateUtc)
            .ToListAsync();

    public Task<Challenge?> GetChallengeByIdAsync(int challengeId) =>
        _db.Challenges
            .Include(c => c.Mentor)
            .Include(c => c.Members)
            .FirstOrDefaultAsync(c => c.ChallengeId == challengeId);

    public Task<List<ChallengeMember>> GetActiveMembershipsForStudentAsync(int studentId, DateTime utcNow) =>
        _db.ChallengeMembers
            .Include(cm => cm.Challenge)
            .Where(cm => cm.UserId == studentId && cm.Challenge != null && cm.Challenge.EndDateUtc >= utcNow)
            .ToListAsync();

    public async Task AddChallengeAsync(Challenge challenge) => await _db.Challenges.AddAsync(challenge);

    public async Task AddChallengeMemberAsync(ChallengeMember member) => await _db.ChallengeMembers.AddAsync(member);

    public Task<List<Announcement>> GetRecentAnnouncementsAsync(int take = 20) =>
        _db.Announcements
            .Include(a => a.Mentor)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(take)
            .ToListAsync();

    public async Task AddAnnouncementAsync(Announcement announcement) => await _db.Announcements.AddAsync(announcement);

    public Task<List<Notification>> GetNotificationsForUserAsync(int userId, int take = 25) =>
        _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAtUtc)
            .Take(take)
            .ToListAsync();

    public Task<List<Notification>> GetUnreadMentorAlertsAsync(int studentId) =>
        _db.Notifications
            .Where(n =>
                n.UserId == studentId &&
                !n.IsRead &&
                (n.Category == "MentorMessage" || n.Category == "MentorChallenge"))
            .OrderByDescending(n => n.CreatedAtUtc)
            .Take(10)
            .ToListAsync();

    public Task<bool> NotificationExistsAsync(int userId, string title, DateTime sinceUtc) =>
        _db.Notifications.AnyAsync(n => n.UserId == userId && n.Title == title && n.CreatedAtUtc >= sinceUtc);

    public async Task AddNotificationAsync(Notification notification) => await _db.Notifications.AddAsync(notification);

    public async Task MarkAllNotificationsReadAsync(int userId)
    {
        var unread = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notification in unread)
        {
            notification.IsRead = true;
        }
    }

    public async Task MarkMentorAlertsReadAsync(int studentId)
    {
        var unread = await _db.Notifications
            .Where(n =>
                n.UserId == studentId &&
                !n.IsRead &&
                (n.Category == "MentorMessage" || n.Category == "MentorChallenge"))
            .ToListAsync();

        foreach (var notification in unread)
        {
            notification.IsRead = true;
        }
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
