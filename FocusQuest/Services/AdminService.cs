using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;
using FocusQuest.ViewModels;

namespace FocusQuest.Services;

/// <summary>
/// Manages system-wide accountability rules, user accounts, rewards catalog,
/// and immutable audit logs for administrative oversight.
/// </summary>
public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IUserRepository _userRepository;
    private readonly IGamificationRepository _gamificationRepository;

    public AdminService(
        IAdminRepository adminRepository,
        IUserRepository userRepository,
        IGamificationRepository gamificationRepository)
    {
        _adminRepository = adminRepository;
        _userRepository = userRepository;
        _gamificationRepository = gamificationRepository;
    }

    public async Task<AdminDashboardViewModel> GetDashboardDataAsync()
    {
        var utcNow = DateTime.UtcNow;
        var users = await _userRepository.GetAllUsersAsync();
        var rewards = await _gamificationRepository.GetAllRewardsAsync();
        var rules = await _adminRepository.GetRuleConfigAsync();
        var logs = await _adminRepository.GetRecentAuditLogsAsync(40);

        return new AdminDashboardViewModel
        {
            TotalUsers = users.Count,
            StudentCount = users.Count(u => u is Student),
            MentorCount = users.Count(u => u is Mentor),
            AdminCount = users.Count(u => u is Admin),
            LockedUsersCount = users.Count(u => u.IsLockedOut(utcNow)),
            ActiveRewardsCount = rewards.Count(r => r.IsActive),
            Rules = rules,
            Users = users,
            Rewards = rewards,
            AuditLogs = logs
        };
    }

    public async Task<SystemRuleConfig> UpdateRulesAsync(int adminId, UpdateRulesViewModel model)
    {
        if (model.DailyXpCap is < 50 or > 5000)
            throw new ValidationException(
                "Daily XP cap must be between 50 and 5000 XP.",
                nameof(model.DailyXpCap));

        if (model.MinSessionMinutes < 5 || model.MaxSessionMinutes > 180)
            throw new ValidationException(
                "Pomodoro session limits must stay within 5 to 180 minutes.",
                nameof(model.MinSessionMinutes));

        if (model.MinSessionMinutes >= model.MaxSessionMinutes)
            throw new ValidationException(
                "Minimum Pomodoro duration must be strictly less than maximum duration.",
                nameof(model.MinSessionMinutes));

        if (model.MinSessionCompletionPercent is < 50 or > 100)
            throw new ValidationException(
                "Minimum session completion percentage must be between 50% and 100%.",
                nameof(model.MinSessionCompletionPercent));

        if (model.MaxFailedLoginAttempts is < 3 or > 15)
            throw new ValidationException(
                "Max failed login attempts must be between 3 and 15.",
                nameof(model.MaxFailedLoginAttempts));

        if (model.LockoutMinutes is < 1 or > 120)
            throw new ValidationException(
                "Lockout duration must be between 1 and 120 minutes.",
                nameof(model.LockoutMinutes));

        if (model.BossDefeatBonusXp < 0 || model.BossDefeatBonusCoins < 0)
            throw new ValidationException(
                "Boss defeat bonuses cannot be negative.",
                nameof(model.BossDefeatBonusXp));

        var config = await _adminRepository.GetRuleConfigAsync();
        config.DailyXpCap = model.DailyXpCap;
        config.MinSessionMinutes = model.MinSessionMinutes;
        config.MaxSessionMinutes = model.MaxSessionMinutes;
        config.MinSessionCompletionPercent = model.MinSessionCompletionPercent;
        config.MaxFailedLoginAttempts = model.MaxFailedLoginAttempts;
        config.LockoutMinutes = model.LockoutMinutes;
        config.BossDefeatBonusXp = model.BossDefeatBonusXp;
        config.BossDefeatBonusCoins = model.BossDefeatBonusCoins;
        config.UpdatedAtUtc = DateTime.UtcNow;

        await _adminRepository.AddAuditLogAsync(new AuditLog
        {
            AdminId = adminId,
            Action = "RULES_UPDATED",
            Details = $"DailyXpCap={config.DailyXpCap}, Pomodoro={config.MinSessionMinutes}-{config.MaxSessionMinutes}m ({config.MinSessionCompletionPercent}%), Lockout={config.MaxFailedLoginAttempts} fails/{config.LockoutMinutes}m.",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _adminRepository.SaveChangesAsync();
        return config;
    }

    public async Task<User> ToggleUserActiveAsync(int adminId, int targetUserId)
    {
        if (adminId == targetUserId)
            throw new RuleViolationException(
                "You cannot deactivate your own administrator account.",
                "SELF_DEACTIVATION_BLOCKED");

        var user = await _userRepository.GetByIdAsync(targetUserId)
            ?? throw new RecordNotFoundException("User", targetUserId);

        user.IsActive = !user.IsActive;

        await _adminRepository.AddAuditLogAsync(new AuditLog
        {
            AdminId = adminId,
            Action = "USER_STATUS_CHANGED",
            Details = $"Set {user.RoleName} '{user.Email}' active={user.IsActive}.",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _userRepository.SaveChangesAsync();
        return user;
    }

    public async Task<User> UnlockUserAsync(int adminId, int targetUserId)
    {
        var user = await _userRepository.GetByIdAsync(targetUserId)
            ?? throw new RecordNotFoundException("User", targetUserId);

        user.ResetFailedLogins();

        await _adminRepository.AddAuditLogAsync(new AuditLog
        {
            AdminId = adminId,
            Action = "USER_UNLOCKED",
            Details = $"Reset failed login attempts and unlocked '{user.Email}'.",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _userRepository.SaveChangesAsync();
        return user;
    }

    public async Task<Reward> CreateRewardAsync(int adminId, CreateRewardViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.RewardName))
            throw new ValidationException("Reward name is required.", nameof(model.RewardName));

        if (model.CoinCost <= 0)
            throw new ValidationException("Coin cost must be greater than zero.", nameof(model.CoinCost));

        var reward = new Reward
        {
            RewardName = model.RewardName.Trim(),
            CoinCost = model.CoinCost,
            Description = model.Description?.Trim(),
            IsActive = true
        };

        await _gamificationRepository.AddRewardAsync(reward);
        await _adminRepository.AddAuditLogAsync(new AuditLog
        {
            AdminId = adminId,
            Action = "REWARD_CREATED",
            Details = $"Added reward '{reward.RewardName}' ({reward.CoinCost} coins).",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _gamificationRepository.SaveChangesAsync();
        return reward;
    }

    public async Task<Reward> ToggleRewardActiveAsync(int adminId, int rewardId)
    {
        var reward = await _gamificationRepository.GetRewardByIdAsync(rewardId)
            ?? throw new RecordNotFoundException("Reward", rewardId);

        reward.IsActive = !reward.IsActive;

        await _adminRepository.AddAuditLogAsync(new AuditLog
        {
            AdminId = adminId,
            Action = "REWARD_STATUS_CHANGED",
            Details = $"Set reward '{reward.RewardName}' active={reward.IsActive}.",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _gamificationRepository.SaveChangesAsync();
        return reward;
    }
}
