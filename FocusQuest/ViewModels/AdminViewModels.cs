using System.ComponentModel.DataAnnotations;
using FocusQuest.Models;

namespace FocusQuest.ViewModels;

public class UpdateRulesViewModel
{
    [Range(50, 5000)]
    public int DailyXpCap { get; set; } = 300;

    [Range(5, 60)]
    public int MinSessionMinutes { get; set; } = 15;

    [Range(15, 180)]
    public int MaxSessionMinutes { get; set; } = 60;

    [Range(50, 100)]
    public int MinSessionCompletionPercent { get; set; } = 80;

    [Range(3, 15)]
    public int MaxFailedLoginAttempts { get; set; } = 5;

    [Range(1, 120)]
    public int LockoutMinutes { get; set; } = 15;

    [Range(10, 1000)]
    public int BossDefeatBonusXp { get; set; } = 100;

    [Range(5, 500)]
    public int BossDefeatBonusCoins { get; set; } = 50;
}

public class CreateRewardViewModel
{
    [Required, StringLength(120)]
    public string RewardName { get; set; } = string.Empty;

    [Range(1, 100000)]
    public int CoinCost { get; set; } = 50;

    [StringLength(400)]
    public string? Description { get; set; }
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int StudentCount { get; set; }
    public int MentorCount { get; set; }
    public int AdminCount { get; set; }
    public int LockedUsersCount { get; set; }
    public int ActiveRewardsCount { get; set; }
    public SystemRuleConfig Rules { get; set; } = new();
    public List<User> Users { get; set; } = new();
    public List<Reward> Rewards { get; set; } = new();
    public List<AuditLog> AuditLogs { get; set; } = new();
}
